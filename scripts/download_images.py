"""
Download Cleaned White product images from Google Drive.

Prerequisites:
  pip install gdown pillow requests

Usage:
  python3 scripts/download_images.py

The image_manifest.json in Data/ maps each original filename to its Google Drive
file ID and target local path. Images are saved as PNG under Data/Images/.

Note: Google Drive files must be shared as "Anyone with the link – Viewer"
before this script can download them without authentication.
"""

import json
import os
import re
import sys
import time
import requests
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
MANIFEST_PATH = ROOT / "Data" / "image_manifest.json"
IMAGES_ROOT = ROOT / "Data" / "Images"


def gdrive_direct_url(file_id: str) -> str:
    return f"https://drive.google.com/uc?export=download&id={file_id}&confirm=t"


def download_image(file_id: str, dest: Path) -> bool:
    url = gdrive_direct_url(file_id)
    headers = {"User-Agent": "Mozilla/5.0"}

    try:
        session = requests.Session()
        resp = session.get(url, headers=headers, allow_redirects=True, timeout=30)

        # Google Drive sometimes redirects to a virus-scan confirmation page
        if resp.status_code == 200 and b"<!DOCTYPE" in resp.content[:100]:
            # Extract confirm token from HTML
            match = re.search(rb'confirm=([0-9A-Za-z_\-]+)', resp.content)
            if match:
                token = match.group(1).decode()
                resp = session.get(
                    f"https://drive.google.com/uc?export=download&id={file_id}&confirm={token}",
                    headers=headers,
                    allow_redirects=True,
                    timeout=30,
                )

        if resp.status_code != 200:
            print(f"  ERROR {resp.status_code}: {file_id}")
            return False

        content = resp.content

        # If it's a JPEG, convert to PNG via Pillow
        if content[:3] == b"\xff\xd8\xff":
            try:
                from PIL import Image
                import io
                img = Image.open(io.BytesIO(content))
                buf = io.BytesIO()
                img.save(buf, format="PNG")
                content = buf.getvalue()
            except ImportError:
                pass  # Save as-is; rename extension handled below

        dest.parent.mkdir(parents=True, exist_ok=True)
        dest.write_bytes(content)
        return True

    except Exception as exc:
        print(f"  EXCEPTION: {exc}")
        return False


def main():
    if not MANIFEST_PATH.exists():
        print(f"Manifest not found: {MANIFEST_PATH}")
        sys.exit(1)

    with open(MANIFEST_PATH) as f:
        manifest = json.load(f)

    total = len(manifest)
    ok = 0
    skipped = 0
    failed = []

    for original_filename, info in manifest.items():
        folder = info.get("folder")
        variant = info.get("variant")
        file_id = info.get("file_id")

        if not file_id:
            print(f"  SKIP (no file ID): {original_filename}")
            skipped += 1
            continue

        dest = IMAGES_ROOT / folder / f"{variant}.png"

        if dest.exists():
            print(f"  EXISTS: {dest.relative_to(ROOT)}")
            skipped += 1
            ok += 1
            continue

        print(f"  Downloading {folder}/{variant}.png  ({file_id[:20]}...)")
        success = download_image(file_id, dest)

        if success:
            size_kb = dest.stat().st_size // 1024
            print(f"    Saved {size_kb} KB")
            ok += 1
        else:
            failed.append(original_filename)

        time.sleep(0.5)  # Avoid rate limiting

    print(f"\nDone: {ok}/{total} images ready, {len(failed)} failed")

    if failed:
        print("\nFailed images:")
        for f in failed:
            print(f"  {f}  (file_id: {manifest[f]['file_id']})")
        print(
            "\nIf all downloads failed, ensure files are shared as "
            "'Anyone with the link – Viewer' in Google Drive."
        )


if __name__ == "__main__":
    main()
