# Amanet Web

Angular standalone frontend for the Amanet Social Outreach Agent.

## Run locally

Requirements: Node.js 24.15 or newer in the 24.x line and npm.

1. Start the ASP.NET API with the `Amanet.Api` Visual Studio launch profile (it listens on `https://localhost:53647`).
2. Open PowerShell in this directory, then install dependencies and start Angular:

   ```powershell
   npm install
   npm start
   ```

3. Open `http://localhost:4200`.

The Angular development server proxies `/api` and `/health` to the local API. If the API uses a different port, update `proxy.conf.json`. The Angular environment files use `/api` as the base path; for another deployment, configure a same-origin reverse proxy or change `src/environments/environment.ts`.

Run `npm run format` to format Angular TypeScript, HTML, CSS, and repository JSON configuration with Prettier. Run `npm run format:check` to check formatting without changing files.

On Windows, if your repository path contains an ampersand (`&`), map the repository to a drive letter before running the commands because the Angular build tooling does not handle that character in its physical path reliably. For example, from PowerShell run `subst W: "C:\path\to\repository"`, then `Set-Location W:\frontend\amanet-web`.

Search, analysis, and message generation require configured real providers. The UI displays the API's 503 problem response and does not generate demo results. Any API records marked `isSampleData` are visibly labelled. Suggestion approval records a human review decision only; there is no message-sending feature.
