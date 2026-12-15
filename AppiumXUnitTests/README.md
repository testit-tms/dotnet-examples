# Appium XUnit example
Example of tests with Appium and XUnit frameworks and adapter for Test IT

## Setup

1. Install [.NET 8 SDK](https://dotnet.microsoft.com/download)
2. Clone this repository `git clone https://github.com/testit-tms/dotnet-examples.git && cd AppiumXUnitTests`
3. Configure the tests to run in **AppiumXUnitTests/Tms.config.json** file
4. Start Appium Server
5. Run `dotnet test` to upload the results to TMS

## Project structure

* **AppiumXUnitTests/Tests/** – test files
  * **AppiumSiteTests.cs** – simple test examples with [attributes Tms.Adapter.XUnit](https://github.com/testit-tms/adapters-dotnet/tree/main/Tms.Adapter.XUnit)
* **AppiumXUnitTests/DriverFactory.cs** – Appium session factory
* **AppiumXUnitTests/Tms.config.json** - configuration file where specified base options for tests
