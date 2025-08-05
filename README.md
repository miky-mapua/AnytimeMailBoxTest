# AnytimeMailBoxTest

## Overview

This is a framework based on Selenium webdriver, NUnit and C#, created to execute multiple test cases for AnytimeMailBox assessment.

---

### Prerequisites

To run these tests, you must have the following software installed on your machine:

- **Visual Studio 2019**
- **.NET Framework 4.8**
- **Firefox Browser** installed
- **NUnit Test Adapter**

---

### Getting Started

Follow these steps to get the project running on your local machine:

1.  **Clone the repository:**
    ```
    git clone <Your-Repository-URL>
    ```

2.  **Open the solution:**
    Open the `NewTestProject.sln` file in Visual Studio.

3.  **Restore NuGet Packages:**
    Visual Studio should automatically restore all required packages. If that was not the case, right-click on the solution in the Solution Explorer and select **"Restore NuGet Packages"**.

4.  **Clean and Rebuild the Solution:**
    Right-click the solution and select **"Clean Solution"**, when done, select **"Rebuild Solution"** to ensure all dependencies are downloaded.

---

### How to Run Tests

All tests are configured to run via the Visual Studio Test Explorer.

1.  **Open Test Explorer:**
    In Visual Studio, go to the top menu bar and select **Test > Test Explorer**.

2.  **Run Tests:**
    The Test Explorer pane will display all available tests.
    - Click **"Run All Tests"** to execute all tests in the solution.
    - Right-click on a specific test and select **"Run"** to execute only that test.
    - To debug a test, right-click on it and select **"Debug"**.

---

### Project Structure

The project is organized using a layered architecture:

- **`AnytimeMailBoxTest.cs`**: The main test class. This file contains the test methods.
- **`Framework/BaseTest.cs`**: The base test class that handles the setup.
- **`Pages/MainPage.cs`**: The page object class for Anytime Mailbox Homepage.
- **`Pages/SearchPage.cs`**: The page object class for Anytime Mailbox search results page.
- **`Pages/LoginPage.cs`**: The page object class for Anytime Mailbox Login page.

---

**Author:** Michael