# The Velvet Crumb & Café

A modern, mobile-inspired bakery ordering system built with **Visual Basic .NET**, **Windows Forms**, **Visual Studio 2022**, and **.NET 8**.

The application demonstrates a complete bakery ordering flow, including product browsing, customization, cart management, delivery or store pickup, payment selection, and order confirmation.

![Welcome Screen](ReferenceDesigns/01_Welcome.png)

## Features

* Modern mobile-style Windows Forms interface
* Responsive header, scrollable content area, and fixed action buttons
* Welcome screen with custom branding and bakery hero image
* Product categories:

  * Cakes
  * Pastries
  * Hot Coffee & Beverages
  * Daily Breads
* Product filtering and product-detail views
* Product photos with reusable image frames
* Quantity increase and decrease controls
* Category-based product customization
* Ingredients and customer-review dialogs
* In-memory shopping cart
* Cart item editing and removal
* Delivery and store-pickup options
* Automatic subtotal, delivery fee, and total calculation
* Cash on Delivery and demonstration card-payment options
* Customer and payment-detail validation
* Random order-number generation
* Order confirmation and estimated delivery or pickup information
* No database or external NuGet packages required

## Technology

* **Language:** Visual Basic .NET
* **Framework:** .NET 8
* **Application Type:** Windows Forms
* **IDE:** Visual Studio 2022
* **Target Framework:** `net8.0-windows`
* **Platform:** Any CPU

## Requirements

Install the following before opening the project:

* Visual Studio 2022
* .NET 8 SDK
* Visual Studio workload: **.NET desktop development**

## Getting Started

1. Download and extract the project ZIP file.
2. Open the extracted project folder.
3. Double-click `VelvetCrumbCafe.sln`.
4. Allow Visual Studio to load the project.
5. Press **F5** or select **Start** to run the application.

The project does not require a database setup, package installation, or internet connection.

## Application Flow

1. **Welcome** – Enter the bakery or browse the menu.
2. **Menu** – Browse categories and view available products.
3. **Product Details** – Select quantity and customization options.
4. **Your Order** – Review cart items and enter customer details.
5. **Payment** – Select Cash on Delivery or demonstration Card Payment.
6. **Confirmation** – View the order number, total, and estimated time.

## Sample Products

| Product                  | Category               |        Price |
| ------------------------ | ---------------------- | -----------: |
| Chocolate Icing Cake     | Cakes                  | LKR 2,500.00 |
| Vanilla Celebration Cake | Cakes                  | LKR 1,800.00 |
| Garlic Bread             | Daily Breads           |   LKR 350.00 |
| Butter Croissant         | Pastries               |   LKR 450.00 |
| Cappuccino               | Hot Coffee & Beverages |   LKR 650.00 |
| Iced Chocolate           | Hot Coffee & Beverages |   LKR 750.00 |

A delivery fee of **LKR 300.00** is added only when the Delivery option is selected. Store Pickup has no delivery fee.

## Project Structure

```text
VelvetCrumbCafe/
├── Controls/
│   ├── ImageFrame.vb
│   ├── ModernButton.vb
│   ├── ModernPanel.vb
│   └── ModernTextBox.vb
├── Models/
│   ├── CartItem.vb
│   └── Product.vb
├── ReferenceDesigns/
│   ├── 01_Welcome.png
│   ├── 02_Menu.png
│   ├── 03_Product.png
│   ├── 04_Order.png
│   ├── 05_Payment.png
│   └── 06_Confirmation.png
├── Resources/
│   ├── Brand/
│   │   ├── VelvetCrumbCafe.ico
│   │   └── VelvetCrumbLogo.png
│   ├── Hero/
│   │   └── BakeryHero.jpg
│   └── Products/
│       ├── ButterCroissant.jpg
│       ├── Cappuccino.jpg
│       ├── ChocolateIcingCake.jpg
│       ├── GarlicBread.jpg
│       ├── IcedChocolate.jpg
│       ├── ProductPlaceholder.jpg
│       └── VanillaCelebrationCake.jpg
├── MainForm.vb
├── Program.vb
├── Theme.vb
├── VelvetCrumbCafe.sln
└── VelvetCrumbCafe.vbproj
```

## Replacing Product Images

Product images are stored in:

```text
Resources/Products/
```

To replace an image:

1. Prepare a JPG image with a landscape or square composition.
2. Replace the existing image in `Resources/Products`.
3. Keep the original filename unchanged.
4. Rebuild and run the project.

Required filenames:

```text
ChocolateIcingCake.jpg
VanillaCelebrationCake.jpg
GarlicBread.jpg
ButterCroissant.jpg
Cappuccino.jpg
IcedChocolate.jpg
```

A missing product image automatically falls back to:

```text
ProductPlaceholder.jpg
```

## Replacing the Logo and Hero Image

Logo:

```text
Resources/Brand/VelvetCrumbLogo.png
```

Application icon:

```text
Resources/Brand/VelvetCrumbCafe.ico
```

Welcome-screen hero image:

```text
Resources/Hero/BakeryHero.jpg
```

Keep the filenames unchanged so the application can load the resources correctly.

## Card Payment Demonstration

Card Payment is included only to demonstrate interface behavior and validation.

Validation checks include:

* Cardholder name is required
* Card number must contain exactly 16 digits
* CVV must contain exactly 3 digits
* Expiry month and year must be selected

The application does **not** connect to a real payment gateway and does **not** store card information.

## Data Storage

All application data is stored temporarily in memory.

Closing the application clears:

* Cart items
* Customer information
* Delivery or pickup details
* Payment selections
* Generated order details

A database can be added later if permanent storage is required.

## UI Notes

The interface uses custom Windows Forms controls for:

* Rounded buttons
* Rounded cards and panels
* Modern text fields
* Product image frames
* Hover and selected states
* Consistent brand colours and typography

The layout separates each screen into:

* Fixed header
* Scrollable content area
* Fixed bottom action area where required

This prevents page titles, back buttons, product names, quantity controls, and checkout buttons from overlapping.

## Troubleshooting

### .NET 8 is not available

Open **Visual Studio Installer**, modify Visual Studio 2022, and install:

* `.NET desktop development`
* `.NET 8 SDK`
* `.NET 8 targeting pack`

### Images are not displayed

Confirm that the `Resources` folder is inside the project directory and that the original filenames have not been changed.

### The interface looks too large

Check Windows display scaling. The interface supports common scaling levels, but 100% or 125% may provide the best mobile-style preview on smaller screens.

### The project opens but does not run

Confirm that `VelvetCrumbCafe` is selected as the startup project, then rebuild the solution:

```text
Build > Rebuild Solution
```

## Important Notice

This project is intended for educational, portfolio, and UI demonstration purposes. It is not connected to a production payment service, live inventory system, or permanent customer database.

## License

This project may be used and modified for educational and personal portfolio purposes. Replace the branding and assets before using it for a separate commercial business.
::: 
