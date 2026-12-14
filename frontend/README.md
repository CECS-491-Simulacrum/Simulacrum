# React + TypeScript + Vite

This template provides a minimal setup to get React working in Vite with HMR and some Oxlint rules.

Currently, two official plugins are available:

- [@vitejs/plugin-react](https://github.com/vitejs/vite-plugin-react/blob/main/packages/plugin-react) uses [Oxc](https://oxc.rs)
- [@vitejs/plugin-react-swc](https://github.com/vitejs/vite-plugin-react/blob/main/packages/plugin-react-swc) uses [SWC](https://swc.rs/)


## Generate API Types
Best practices indicate that API types should be generated from the backend's OpenAPI document instead of maintaining them manually.
openapi-typescript is a development tool specifically for generating TypeScript types. It generates output within `/src/types/api.ts`, and this file should not be edited manually. 

With the backend running, enter this CLI command from the frontend everytime the backend API changes:
```powershell
npx openapi-typescript http://localhost:5296/openapi/v1.json -o src/types/api.ts
```

Note: A older Typescript version (5.9.x) had to be installed in order to support the npm package. It run side-by-side with the native version. This workaround can be removed once openapi-typescript supports TypeScript 7. See the [compatibility issue](https://github.com/openapi-ts/openapi-typescript/issues/2841).

## React Compiler

The React Compiler is not enabled on this template because of its impact on dev & build performances. To add it, see [this documentation](https://react.dev/learn/react-compiler/installation).

## Expanding the Oxlint configuration

If you are developing a production application, we recommend enabling type-aware lint rules by installing `oxlint-tsgolint` and editing `.oxlintrc.json`:

```json
{
  "$schema": "./node_modules/oxlint/configuration_schema.json",
  "plugins": ["react", "typescript", "oxc"],
  "options": {
    "typeAware": true
  },
  "rules": {
    "react/rules-of-hooks": "error",
    "react/only-export-components": ["warn", { "allowConstantExport": true }]
  }
}
```

See the [Oxlint rules documentation](https://oxc.rs/docs/guide/usage/linter/rules) for the full list of rules and categories.
