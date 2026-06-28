# The Velvet Crumb & Café — Fixed UI Build

VB.NET Windows Forms application for Visual Studio 2022 and .NET 8 (`net8.0-windows`).

## UI fixes in this build

- Rebuilt every screen inside a strict three-row shell: fixed header, scrollable content, and fixed bottom CTA.
- Removed the overlap that hid page titles and back buttons.
- Reworked rounded controls to use clipped regions, preventing black rectangular corners.
- Replaced fixed-height welcome and confirmation headings with auto-sized centred typography.
- Kept the header visible while the page content scrolls.
- Added automatic scroll reset whenever the user changes screen.
- Restored a true circular confirmation check instead of a stretched pill.
- Added safe padding around bottom buttons.
- Preserved all product, cart, delivery, payment, and confirmation functionality.

## Run

1. Extract the ZIP.
2. Open `VelvetCrumbCafe.sln` in Visual Studio 2022.
3. Ensure **.NET desktop development** and the **.NET 8 SDK** are installed.
4. Press **F5**.

## Replace images

Product images are in `Resources/Products`. Replace the files while retaining their names.
The logo is in `Resources/Brand/VelvetCrumbLogo.png`.
