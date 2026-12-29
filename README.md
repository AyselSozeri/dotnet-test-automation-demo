# dotnet-test-automation-demo

[![Tests](https://github.com/AyselSozeri/dotnet-test-automation-demo/actions/workflows/tests.yml/badge.svg)](https://github.com/AyselSozeri/dotnet-test-automation-demo/actions/workflows/tests.yml)

End-to-end test automation portfolio project written in **C# / .NET 10**. It tests the public demo shop [Sauce Demo](https://www.saucedemo.com) through the browser with **Selenium** and **Playwright**, and tests the public REST API [JSONPlaceholder](https://jsonplaceholder.typicode.com) with **HttpClient**.

The goal of the project is to show the same scenarios implemented with different tools, and a maintainable framework design around them.

## What is covered

| Layer | Tool | Scenarios |
|---|---|---|
| UI | Selenium WebDriver | Login (valid, invalid, locked user), add to cart, full checkout flow |
| UI | Playwright | Login (valid, invalid), add to cart and full checkout flow |
| API | HttpClient | GET one, GET list, GET not found (404), POST create (201) |

## Tech stack

- C# / .NET 10, NUnit 4
- Selenium.WebDriver, Microsoft.Playwright.NUnit
- HttpClient with System.Text.Json
- ExtentReports (HTML report), Microsoft.Extensions.Configuration (settings)
- GitHub Actions (CI)

## Framework design

- **Page Object Model** (`Pages/`): locators and page actions live in page classes, tests only describe the scenario.
- **Explicit waits** in `BasePage`: no `Thread.Sleep`, stable against slow pages and stale elements.
- **Configuration** (`Config/appsettings.json`): base URLs, browser, headless mode and timeout are changed without touching code. Any value can be overridden with an environment variable prefixed with `TEST_` (for example `TEST_Headless=true`).
- **Failure evidence**: Selenium tests save a screenshot and write the error into the HTML report; Playwright tests save a trace (`.zip`) that can be opened in the Trace Viewer.
- **Parallel execution**: test classes run in parallel (NUnit `ParallelScope.Fixtures`, 4 workers). Every test owns its browser/page/client, so tests are isolated.

## Project structure

```
DotnetTestAutomationDemo.slnx
.github/workflows/tests.yml   CI pipeline
DotnetTestAutomationDemo.Tests/
├── ApiTests/          API tests (HttpClient)
├── Config/            appsettings.json
├── Models/            JSON models (Post)
├── Pages/             Page Object classes for Selenium
├── PlaywrightTests/   Playwright tests and base class (trace on failure)
├── Tests/             Selenium tests and BaseTest (driver, screenshot, report)
├── Utils/             DriverFactory, TestSettings, ReportManager
├── GlobalSetup.cs     writes the HTML report after the run
└── ParallelSettings.cs
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Google Chrome (for Selenium)
- Playwright browsers (see below)

## Getting started

```powershell
git clone https://github.com/AyselSozeri/dotnet-test-automation-demo.git
cd dotnet-test-automation-demo
dotnet build

# one-time: download the browser used by Playwright
powershell -ExecutionPolicy Bypass -File DotnetTestAutomationDemo.Tests/bin/Debug/net10.0/playwright.ps1 install chromium
```

## Running the tests

```powershell
dotnet test                                                    # everything
dotnet test --filter "FullyQualifiedName~ApiTests"             # only API tests
dotnet test --filter "FullyQualifiedName~PlaywrightTests"      # only Playwright tests
dotnet test --filter "FullyQualifiedName~LoginTests"           # only Selenium login tests

$env:HEADED="1"; dotnet test --filter "FullyQualifiedName~PlaywrightTests"   # watch Playwright run (PowerShell)
$env:TEST_Headless="true"; dotnet test                                       # Selenium without a browser window (PowerShell)
```

You can also set `"Headless": true` in `DotnetTestAutomationDemo.Tests/Config/appsettings.json`.

## Reports and artifacts

After a run, files are written next to the test binaries (`DotnetTestAutomationDemo.Tests/bin/Debug/net10.0/`):

- `Reports/TestReport.html` – ExtentReports HTML report (Selenium tests)
- `Screenshots/` – screenshots of failed Selenium tests
- `Traces/` – Playwright traces of failed tests. Open one with:

```powershell
powershell -ExecutionPolicy Bypass -File DotnetTestAutomationDemo.Tests/bin/Debug/net10.0/playwright.ps1 show-trace <path-to-trace>.zip
```

## Continuous integration

The workflow in `.github/workflows/tests.yml` runs on every push and pull request to `main`. It restores and builds the solution on Ubuntu, installs the Playwright browser, and runs all 20 tests with Chrome in headless mode (`TEST_Headless=true`).

The report, screenshots and traces are uploaded as the `test-results` artifact of each run, so a failed test can be inspected without reproducing it locally.

## Notes

- The HTML report currently covers the Selenium tests; Playwright and API results are shown in the console and, for failures, in traces.
- The target sites are public demo services. If they are slow or unavailable, tests may fail for reasons unrelated to the code.