// UI and API Automation Assessment

This project is an automation testing framework developed using **C#, NUnit, Selenium WebDriver, and RestSharp**.

It includes:

- API automation for the Restful Booker API.
- UI automation for an Amazon end-to-end scenario.
- Page Object Model (POM) design pattern.
- Pagination and dynamic wait handling.

// Technologies Used

- C#
- .NET
- NUnit
- Selenium WebDriver
- RestSharp
- Newtonsoft.Json
- ChromeDriver
- Visual Studio

// Project Structure

    UIAndAPI_Automation/
    ├── API/
    │   ├── Clients/
    │   ├── Models/
    │   └── Tests/
    ├── UI/
    │   ├── Pages/
    │   └── Tests/
    ├── Utilities/
    ├── README.md
    └── .gitignore

// API Automation

The API test suite covers:

1. Create authentication token.
2. Create a booking.
3. Get all booking IDs.
4. Get a booking by ID.
5. Update a booking using PUT.
6. Partially update a booking using PATCH.
7. Delete a booking.

**Current result: 7 API tests passed.**

// UI Automation

The UI test automates the following scenario:

1. Navigate to Amazon.
2. Search for `Amazonbasics`.
3. Verify the search-result text.
4. Select the `Amazon Basics` brand filter.
5. Search for the exact required product using pagination.
6. Get the product listing price.
7. Open and verify the product page.
8. Compare the listing price with the product-page price.
9. Select a random quantity.
10. Add the product to the cart.
11. Verify the selected quantity and cart count.

// Required Product

The automation keeps the exact product description specified in the assessment:

> Amazon Basics Laptop Bag Sleeve Case Cover Pouch with Handle for Men & Women | 15.6 Inch Laptop with Padded Laptop Compartment | Zipper Closure | Water Repellent Nylon Fabric (Grey)

// Important Note

The UI test runs against the live Amazon website, where product availability and search results can change based on region, inventory, delivery location, and other dynamic factors.

During the latest execution, the exact required product was not available after searching **7 pages and 108 products**. Therefore, the UI test was marked as **Inconclusive**

instead of selecting an unrelated product or producing a misleading result.

// Latest Test Results

| Test Category | Passed | Failed | Inconclusive |
| --- | ---: | ---: | ---: |
| API Tests | 7 | 0 | 0 |
| UI Tests | 0 | 0 | 1 |

// How to Run

1. Clone the repository.
2. Open the `.sln` file in Visual Studio.
3. Restore NuGet packages.
4. Build the solution.
5. Open **Test Explorer**.
6. Click **Run All Tests**.

## Author

**Prajakta Chavan**