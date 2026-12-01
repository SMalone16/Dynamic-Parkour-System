# Security review — classroom preview

Reviewed baseline: f1ca2c4c0bab9aba9596b4c45e28c2e8cfee9bf1. The original repository contained an unnecessary opaque Unity Asset Store Tools editor DLL; this preview removes it and its associated checklist and metadata. No claim is made that the DLL was malicious or triggered a specific security alert. Git history and upstream release artifacts are unchanged; use a fresh approved snapshot, not old releases.

The review examined the tracked file inventory and C# source for obvious external I/O, networking, process execution, native interop and edit-time behavior. The package retains Unity editor tooling and serialized assets required for parkour. Static source inspection is not malware scanning or an exhaustive supply-chain audit; the PDF, FBX, textures, Unity assets and third-party package binaries were not independently scanned or executed. The original Unity project files are retained for reference and are not the student installation route.

No administrator access, security exclusions or disabled antivirus should be needed. Install dependencies only from Unity Registry. Do not import if flagged. Ask IT to approve an exact commit or exported package hash after scanning it on district-managed equipment. Keep editor and dependencies patched. Verify third-party asset rights.

Report security concerns privately through the teacher/IT process. Do not include student information in public issues.
