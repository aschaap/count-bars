Count bars
==========

Windows only. Counts black vertical lines on a white background.

Usage:
count-bars.exe <absolute-or-relative-path-to-file.jpg>

Examples:
count-bars.exe C:\images\img_1.jpg    -> 1
count-bars.exe C:\images\img_2.jpg    -> 3

Expected input:
- JPEG file with black vertical lines on a white background (minimal artifacting).

Output:
- Prints a single integer: the number of detected vertical bars.

Error behavior:
- Wrong number of arguments: prints usage instructions.
- File not found/inaccessible: prints a file-access error.
- Non-JPEG or invalid image: prints a validation error.
- Exceptions are caught and printed; the application will not crash.