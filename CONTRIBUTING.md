# Contributing to GridKey

Start with an issue for changes to shortcuts, click behaviour or screen capture. For a small fix, fork the repository, branch from main and open a focused pull request.

- GridKey.cs contains the launcher and the Aim overlay. Keep desktop input separate from selection and coordinate calculations.
- Run `.\build.cmd test` on Windows. Add a regression test to Tests.cs for changes to zoom or targeting.
- For interactive changes, use a blank test window. Check Num Lock, cancellation, backtracking, the zoom cap and one real click. Include display scale and monitor layout in your test notes.
- Leave binaries and private desktop captures out of commits. Use synthetic images for documentation.
- Be respectful, describe reproducible behaviour and discuss changes on their merits. Contributions use the project's MIT license.
