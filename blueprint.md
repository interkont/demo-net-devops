# Blueprint

## Overview

This project is a .NET Web API that provides weather forecast data and a test endpoint.

## Project Outline

### Style and Design

*   This is a backend API project, so there are no specific styles or designs.

### Features

*   **Test API:**
    *   Exposes a test endpoint at `/test-response`.
    *   Returns a "Hola Mundo" string.
*   **API Documentation:**
    *   Uses .NET's native OpenAPI support for interactive API documentation.
    *   The documentation is available at `/swagger`.

## Current Task

### Goal

Create a basic "hola Mundo" service from a basic GET request `/test-response`, using native OpenAPI support for documentation.

### Plan

1.  Update the `blueprint.md` file to use native OpenAPI.
2.  Create a `Controllers/TestController.cs` with a `GET /test-response` endpoint.
3.  Modify `Program.cs` to add services for controllers and native OpenAPI, then map the controller routes.
