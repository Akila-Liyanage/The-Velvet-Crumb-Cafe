Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Linq
Imports System.Text
Imports System.Windows.Forms

Public Class MainForm
    Inherits Form

    Private Const DeliveryFee As Decimal = 300D

    Private ReadOnly Products As New List(Of Product)()
    Private ReadOnly CartItems As New List(Of CartItem)()
    Private ReadOnly ImageCache As New Dictionary(Of String, Image)(StringComparer.OrdinalIgnoreCase)
    Private ReadOnly CartButtons As New List(Of ModernButton)()

    Private pnlWelcome As Panel = Nothing
    Private pnlMenu As Panel = Nothing
    Private pnlProduct As Panel = Nothing
    Private pnlOrder As Panel = Nothing
    Private pnlPayment As Panel = Nothing
    Private pnlConfirmation As Panel = Nothing

    Private menuProductList As TableLayoutPanel = Nothing
    Private lblMenuProductSection As Label = Nothing

    Private productImageFrame As ImageFrame = Nothing
    Private lblProductName As Label = Nothing
    Private lblProductCategory As Label = Nothing
    Private lblProductPrice As Label = Nothing
    Private lblProductDescription As Label = Nothing
    Private lblProductQuantity As Label = Nothing
    Private lblOptionOneTitle As Label = Nothing
    Private lblOptionTwoTitle As Label = Nothing
    Private lblOptionThreeTitle As Label = Nothing
    Private cmbOptionOne As ComboBox = Nothing
    Private cmbOptionTwo As ComboBox = Nothing
    Private cmbOptionThree As ComboBox = Nothing
    Private lblCakeMessage As Label = Nothing
    Private txtCakeMessage As ModernTextBox = Nothing
    Private btnAddToCart As ModernButton = Nothing

    Private cartItemList As TableLayoutPanel = Nothing
    Private lblSubtotal As Label = Nothing
    Private lblDeliveryFee As Label = Nothing
    Private lblGrandTotal As Label = Nothing
    Private btnDelivery As ModernButton = Nothing
    Private btnPickup As ModernButton = Nothing
    Private txtCustomerName As ModernTextBox = Nothing
    Private txtPhone As ModernTextBox = Nothing
    Private deliveryFieldsPanel As Control = Nothing
    Private pickupFieldsPanel As Control = Nothing
    Private txtDeliveryAddress As ModernTextBox = Nothing
    Private dtpPickupDate As DateTimePicker = Nothing
    Private cmbPickupTime As ComboBox = Nothing

    Private lblPaymentTotal As Label = Nothing
    Private btnCash As ModernButton = Nothing
    Private btnCard As ModernButton = Nothing
    Private cashInfoPanel As Control = Nothing
    Private cardDetailsPanel As Control = Nothing
    Private txtCardholder As ModernTextBox = Nothing
    Private txtCardNumber As ModernTextBox = Nothing
    Private cmbExpiryMonth As ComboBox = Nothing
    Private cmbExpiryYear As ComboBox = Nothing
    Private txtCvv As ModernTextBox = Nothing
    Private btnVisa As ModernButton = Nothing
    Private btnMasterCard As ModernButton = Nothing

    Private lblConfirmationOrderNumber As Label = Nothing
    Private lblConfirmationCustomer As Label = Nothing
    Private lblConfirmationPayment As Label = Nothing
    Private lblConfirmationOrderType As Label = Nothing
    Private lblConfirmationTotal As Label = Nothing
    Private lblConfirmationEta As Label = Nothing

    Private SelectedProduct As Product = Nothing
    Private ProductQuantity As Integer = 1
    Private CurrentOrderType As String = "Delivery"
    Private CurrentPaymentMethod As String = "Cash on Delivery"
    Private CurrentCardType As String = "Visa"
    Private CurrentOrderNumber As String = String.Empty

    Public Sub New()
        Text = "The Velvet Crumb & Café"
        StartPosition = FormStartPosition.CenterScreen
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        MinimizeBox = True
        BackColor = Theme.Cream
        Font = Theme.BodyFont(10.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        DoubleBuffered = True
        KeyPreview = True

        Dim workArea As Rectangle = Screen.PrimaryScreen.WorkingArea
        Dim targetWidth As Integer = Math.Min(500, Math.Max(420, workArea.Width - 80))
        Dim targetHeight As Integer = Math.Min(900, Math.Max(640, workArea.Height - 70))
        ClientSize = New Size(targetWidth, targetHeight)
        MinimumSize = New Size(420, 640)
        MaximumSize = New Size(520, 960)

        InitializeProducts()
        SelectedProduct = Products(0)

        BuildWelcomeScreen()
        BuildMenuScreen()
        BuildProductScreen()
        BuildOrderScreen()
        BuildPaymentScreen()
        BuildConfirmationScreen()

        Controls.Add(pnlWelcome)
        Controls.Add(pnlMenu)
        Controls.Add(pnlProduct)
        Controls.Add(pnlOrder)
        Controls.Add(pnlPayment)
        Controls.Add(pnlConfirmation)

        DisplayProducts(Nothing)
        LoadSelectedProduct()
        RefreshCart()
        RefreshCartCount()
        SetOrderType("Delivery")
        SetPaymentMethod("Cash on Delivery")
        ShowScreen(pnlWelcome)
    End Sub

    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        For Each image As Image In ImageCache.Values
            image.Dispose()
        Next
        MyBase.OnFormClosed(e)
    End Sub

    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        If e.KeyCode = Keys.Escape Then
            If pnlProduct.Visible Then
                ShowScreen(pnlMenu)
            ElseIf pnlOrder.Visible Then
                ShowScreen(pnlMenu)
            ElseIf pnlPayment.Visible Then
                ShowScreen(pnlOrder)
            ElseIf pnlConfirmation.Visible Then
                ShowScreen(pnlMenu)
            ElseIf pnlMenu.Visible Then
                ShowScreen(pnlWelcome)
            End If
        End If
        MyBase.OnKeyDown(e)
    End Sub

    Private Sub InitializeProducts()
        Products.Add(New Product With {
            .Id = 1,
            .Name = "Chocolate Icing Cake",
            .Category = "Cakes",
            .Description = "Moist chocolate sponge layered with rich chocolate icing. Smooth, decadent and made for celebrations.",
            .Price = 2500D,
            .Ingredients = "Wheat flour, cocoa powder, eggs, butter, milk, sugar, vanilla and chocolate icing.",
            .ImageFile = "ChocolateIcingCake.jpg"
        })
        Products.Add(New Product With {
            .Id = 2,
            .Name = "Vanilla Celebration Cake",
            .Category = "Cakes",
            .Description = "Soft vanilla sponge with silky butter cream and a light celebration finish.",
            .Price = 1800D,
            .Ingredients = "Wheat flour, eggs, butter, milk, sugar, vanilla and butter cream.",
            .ImageFile = "VanillaCelebrationCake.jpg"
        })
        Products.Add(New Product With {
            .Id = 3,
            .Name = "Garlic Bread",
            .Category = "Daily Breads",
            .Description = "Fresh bread brushed with garlic butter and herbs, baked until beautifully golden.",
            .Price = 350D,
            .Ingredients = "Wheat flour, yeast, water, butter, garlic, parsley and salt.",
            .ImageFile = "GarlicBread.jpg"
        })
        Products.Add(New Product With {
            .Id = 4,
            .Name = "Butter Croissant",
            .Category = "Pastries",
            .Description = "A crisp, buttery and flaky croissant with a soft layered centre.",
            .Price = 450D,
            .Ingredients = "Wheat flour, butter, milk, yeast, sugar, egg and salt.",
            .ImageFile = "ButterCroissant.jpg"
        })
        Products.Add(New Product With {
            .Id = 5,
            .Name = "Cappuccino",
            .Category = "Hot Coffee & Beverages",
            .Description = "Fresh espresso balanced with steamed milk and a smooth layer of milk foam.",
            .Price = 650D,
            .Ingredients = "Espresso, steamed milk and milk foam.",
            .ImageFile = "Cappuccino.jpg"
        })
        Products.Add(New Product With {
            .Id = 6,
            .Name = "Iced Chocolate",
            .Category = "Hot Coffee & Beverages",
            .Description = "A smooth chilled chocolate drink served with milk and ice.",
            .Price = 750D,
            .Ingredients = "Chocolate, milk, sugar, ice and whipped cream.",
            .ImageFile = "IcedChocolate.jpg"
        })
    End Sub

#Region "Screen construction"

    Private Sub BuildWelcomeScreen()
        pnlWelcome = CreateScreen()

        Dim body As Panel
        Dim content As TableLayoutPanel
        body = CreateScrollableBody(content, New Padding(22, 18, 22, 30))

        Dim logo As PictureBox = CreateLogoPictureBox(220)
        AddRow(content, logo, New Padding(0, 0, 0, 4))

        AddRow(content, CreateCenteredAutoLabel("The Velvet Crumb & Café", Theme.HeadingFont(23.0F), Theme.Burgundy, 12), New Padding(4, 0, 4, 2))
        AddRow(content, CreateCenteredAutoLabel("BAKERY & BEVERAGES", Theme.BodySemibold(9.8F), Theme.Gold, 8), New Padding(0, 0, 0, 10))

        Dim hero As New ImageFrame With {
            .Height = 220,
            .Dock = DockStyle.Fill,
            .DisplayImage = GetCachedImage(Theme.AssetPath("Resources", "Hero", "BakeryHero.jpg")),
            .CropImage = True,
            .CornerRadius = 26,
            .Margin = New Padding(0)
        }
        AddRow(content, hero, New Padding(0, 0, 0, 20))

        AddRow(content, CreateCenteredAutoLabel("Freshly baked," & Environment.NewLine & "beautifully served.", Theme.HeadingFont(22.0F), Theme.Burgundy, 12), New Padding(8, 0, 8, 8))
        AddRow(content, CreateCenteredAutoLabel("Handcrafted cakes, flaky pastries, artisan breads and comforting coffee — made with care, just for you.", Theme.BodyFont(10.0F), Theme.MutedText, 10), New Padding(14, 0, 14, 18))

        Dim enterButton As ModernButton = CreatePrimaryButton("ENTER THE BAKERY", 58)
        AddHandler enterButton.Click, Sub(sender As Object, e As EventArgs) ShowScreen(pnlMenu)
        AddRow(content, enterButton, New Padding(0, 0, 0, 10))

        Dim browseButton As ModernButton = CreateOutlineButton("BROWSE MENU", 54)
        AddHandler browseButton.Click, Sub(sender As Object, e As EventArgs) ShowScreen(pnlMenu)
        AddRow(content, browseButton, New Padding(0, 0, 0, 18))

        AddRow(content, CreateCenteredLabel("EST. 2026", 9.2F, Theme.Gold, Theme.BodySemibold(9.2F), 30), New Padding(0))
        AttachScreenLayout(pnlWelcome, Nothing, body, Nothing)
    End Sub

    Private Sub BuildMenuScreen()
        pnlMenu = CreateScreen()

        Dim header As Panel = CreateHeader("Our Menu", Sub() ShowScreen(pnlWelcome), True)
        Dim body As Panel
        Dim content As TableLayoutPanel
        body = CreateScrollableBody(content, New Padding(20, 16, 20, 34))

        Dim logo As PictureBox = CreateLogoPictureBox(138)
        AddRow(content, logo, New Padding(0, 0, 0, 6))
        AddRow(content, CreateSectionTitle("Browse by Category"), New Padding(0, 0, 0, 8))

        AddRow(content, CreateCategoryCard("CK", "Cakes", "Celebration cakes and sweet favourites", "Cakes"), New Padding(0, 0, 0, 10))
        AddRow(content, CreateCategoryCard("PA", "Pastries", "Buttery, flaky and freshly baked", "Pastries"), New Padding(0, 0, 0, 10))
        AddRow(content, CreateCategoryCard("CF", "Hot Coffee & Beverages", "Warm and refreshing drinks", "Hot Coffee & Beverages"), New Padding(0, 0, 0, 10))
        AddRow(content, CreateCategoryCard("BR", "Daily Breads", "Fresh breads baked every day", "Daily Breads"), New Padding(0, 0, 0, 14))

        Dim productHeader As New TableLayoutPanel With {
            .AutoSize = True,
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .BackColor = Color.Transparent,
            .Margin = New Padding(0)
        }
        productHeader.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        productHeader.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 104.0F))
        lblMenuProductSection = CreateSectionTitle("Popular Today")
        lblMenuProductSection.Dock = DockStyle.Fill
        Dim btnViewAll As ModernButton = CreateOutlineButton("VIEW ALL", 38)
        btnViewAll.Font = Theme.BodySemibold(8.8F)
        btnViewAll.Margin = New Padding(8, 0, 0, 0)
        AddHandler btnViewAll.Click, Sub(sender As Object, e As EventArgs) DisplayProducts(Nothing)
        productHeader.Controls.Add(lblMenuProductSection, 0, 0)
        productHeader.Controls.Add(btnViewAll, 1, 0)
        AddRow(content, productHeader, New Padding(0, 4, 0, 10))

        menuProductList = CreateVerticalList()
        AddRow(content, menuProductList, New Padding(0))

        AttachScreenLayout(pnlMenu, header, body, Nothing)
    End Sub

    Private Sub BuildProductScreen()
        pnlProduct = CreateScreen()

        Dim header As Panel = CreateHeader("Product Details", Sub() ShowScreen(pnlMenu), True)
        Dim footer As Panel = CreateStickyFooter()
        btnAddToCart = CreatePrimaryButton("ADD TO CART", 58)
        btnAddToCart.Dock = DockStyle.Fill
        btnAddToCart.Margin = New Padding(0)
        AddHandler btnAddToCart.Click, AddressOf AddSelectedProductToCart
        footer.Controls.Add(btnAddToCart)

        Dim body As Panel
        Dim content As TableLayoutPanel
        body = CreateScrollableBody(content, New Padding(20, 14, 20, 30))

        Dim miniLogo As PictureBox = CreateLogoPictureBox(92)
        AddRow(content, miniLogo, New Padding(0, 0, 0, 8))

        productImageFrame = New ImageFrame With {
            .Height = 270,
            .Dock = DockStyle.Fill,
            .CornerRadius = 24,
            .PlaceholderTitle = "PRODUCT IMAGE",
            .Margin = New Padding(0)
        }
        AddRow(content, productImageFrame, New Padding(0, 0, 0, 14))

        Dim infoCard As New ModernPanel With {
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .Dock = DockStyle.Fill,
            .Padding = New Padding(18),
            .CornerRadius = 22
        }
        'Keep product text on a full-width row so long names never collide
        'with the quantity selector. The selector is intentionally placed below.
        Dim infoTable As TableLayoutPanel = CreateInnerTable(1)
        infoTable.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))

        Dim leftInfo As TableLayoutPanel = CreateInnerTable(1)
        lblProductName = CreateLabel("Product", Theme.HeadingFont(20.0F), Theme.DarkText, ContentAlignment.MiddleLeft, True)
        lblProductName.AutoSize = True
        lblProductName.MaximumSize = New Size(410, 0)
        lblProductCategory = CreateLabel("Category", Theme.BodySemibold(9.5F), Theme.Gold, ContentAlignment.MiddleLeft, True)
        lblProductCategory.AutoSize = True
        lblProductPrice = CreateLabel("LKR 0.00", Theme.BodySemibold(16.0F), Theme.Burgundy, ContentAlignment.MiddleLeft, True)
        lblProductPrice.AutoSize = True
        AddRow(leftInfo, lblProductName, New Padding(0, 0, 0, 2))
        AddRow(leftInfo, lblProductCategory, New Padding(0, 0, 0, 4))
        AddRow(leftInfo, lblProductPrice, New Padding(0))
        AddRow(infoTable, leftInfo, New Padding(0, 0, 0, 12))

        Dim quantityRow As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Color.Transparent,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        quantityRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 42.0F))
        quantityRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 58.0F))

        Dim quantityTitle As Label = CreateLabel("QUANTITY", Theme.BodySemibold(9.2F), Theme.Gold, ContentAlignment.MiddleLeft, False)
        quantityTitle.Dock = DockStyle.Fill
        Dim quantityBox As ModernPanel = CreateQuantityBox()
        quantityBox.MinimumSize = New Size(190, 58)
        quantityBox.Margin = New Padding(12, 0, 0, 0)
        quantityRow.Controls.Add(quantityTitle, 0, 0)
        quantityRow.Controls.Add(quantityBox, 1, 0)
        AddRow(infoTable, quantityRow, New Padding(0))

        infoTable.Dock = DockStyle.Top
        infoCard.Controls.Add(infoTable)
        AddRow(content, infoCard, New Padding(0, 0, 0, 12))

        lblProductDescription = CreateLabel("Description", Theme.BodyFont(10.2F), Theme.MutedText, ContentAlignment.MiddleLeft, True)
        lblProductDescription.AutoSize = True
        lblProductDescription.Padding = New Padding(4, 2, 4, 2)
        AddRow(content, lblProductDescription, New Padding(0, 0, 0, 12))

        Dim tagRow As TableLayoutPanel = CreateInnerTable(3)
        tagRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33F))
        tagRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33F))
        tagRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.34F))
        tagRow.Controls.Add(CreateTag("BEST SELLER"), 0, 0)
        tagRow.Controls.Add(CreateTag("FRESH DAILY"), 1, 0)
        tagRow.Controls.Add(CreateTag("HANDCRAFTED"), 2, 0)
        AddRow(content, tagRow, New Padding(0, 0, 0, 14))

        Dim customizationCard As New ModernPanel With {
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .Dock = DockStyle.Fill,
            .Padding = New Padding(18),
            .CornerRadius = 22
        }
        Dim customizationTable As TableLayoutPanel = CreateInnerTable(1)
        AddRow(customizationTable, CreateSectionTitle("Customize Your Order"), New Padding(0, 0, 0, 10))

        lblOptionOneTitle = CreateFieldLabel("Option One")
        cmbOptionOne = CreateComboBox()
        AddRow(customizationTable, lblOptionOneTitle, New Padding(0, 0, 0, 4))
        AddRow(customizationTable, cmbOptionOne, New Padding(0, 0, 0, 10))

        lblOptionTwoTitle = CreateFieldLabel("Option Two")
        cmbOptionTwo = CreateComboBox()
        AddRow(customizationTable, lblOptionTwoTitle, New Padding(0, 0, 0, 4))
        AddRow(customizationTable, cmbOptionTwo, New Padding(0, 0, 0, 10))

        lblOptionThreeTitle = CreateFieldLabel("Option Three")
        cmbOptionThree = CreateComboBox()
        AddRow(customizationTable, lblOptionThreeTitle, New Padding(0, 0, 0, 4))
        AddRow(customizationTable, cmbOptionThree, New Padding(0, 0, 0, 10))

        lblCakeMessage = CreateFieldLabel("Message on Cake (Optional)")
        txtCakeMessage = New ModernTextBox With {
            .Dock = DockStyle.Fill,
            .PlaceholderText = "Happy Birthday!",
            .MaxLength = 30,
            .Height = 50
        }
        AddRow(customizationTable, lblCakeMessage, New Padding(0, 0, 0, 4))
        AddRow(customizationTable, txtCakeMessage, New Padding(0))

        customizationTable.Dock = DockStyle.Top
        customizationCard.Controls.Add(customizationTable)
        AddRow(content, customizationCard, New Padding(0, 0, 0, 12))

        Dim actionRow As TableLayoutPanel = CreateInnerTable(3)
        actionRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33F))
        actionRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33F))
        actionRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.34F))
        Dim btnIngredients As ModernButton = CreateOutlineButton("INGREDIENTS", 48)
        Dim btnReviews As ModernButton = CreateOutlineButton("REVIEWS", 48)
        Dim btnShare As ModernButton = CreateOutlineButton("SHARE", 48)
        btnIngredients.Margin = New Padding(0, 0, 5, 0)
        btnReviews.Margin = New Padding(5, 0, 5, 0)
        btnShare.Margin = New Padding(5, 0, 0, 0)
        btnIngredients.Font = Theme.BodySemibold(8.2F)
        btnReviews.Font = Theme.BodySemibold(8.2F)
        btnShare.Font = Theme.BodySemibold(8.2F)
        AddHandler btnIngredients.Click, AddressOf ShowIngredients
        AddHandler btnReviews.Click, AddressOf ShowReviews
        AddHandler btnShare.Click, AddressOf ShareProduct
        actionRow.Controls.Add(btnIngredients, 0, 0)
        actionRow.Controls.Add(btnReviews, 1, 0)
        actionRow.Controls.Add(btnShare, 2, 0)
        AddRow(content, actionRow, New Padding(0, 0, 0, 12))

        Dim navigationRow As TableLayoutPanel = CreateInnerTable(2)
        navigationRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        navigationRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        Dim btnPrevious As ModernButton = CreateOutlineButton("←  PREVIOUS", 50)
        Dim btnNext As ModernButton = CreateOutlineButton("NEXT  →", 50)
        btnPrevious.Margin = New Padding(0, 0, 6, 0)
        btnNext.Margin = New Padding(6, 0, 0, 0)
        AddHandler btnPrevious.Click, Sub(sender As Object, e As EventArgs) NavigateProduct(-1)
        AddHandler btnNext.Click, Sub(sender As Object, e As EventArgs) NavigateProduct(1)
        navigationRow.Controls.Add(btnPrevious, 0, 0)
        navigationRow.Controls.Add(btnNext, 1, 0)
        AddRow(content, navigationRow, New Padding(0))

        AttachScreenLayout(pnlProduct, header, body, footer)
    End Sub

    Private Sub BuildOrderScreen()
        pnlOrder = CreateScreen()

        Dim header As Panel = CreateHeader("Your Order", Sub() ShowScreen(pnlMenu), True)
        Dim footer As Panel = CreateStickyFooter()
        Dim btnContinue As ModernButton = CreatePrimaryButton("CONTINUE TO PAYMENT", 58)
        btnContinue.Dock = DockStyle.Fill
        btnContinue.Margin = New Padding(0)
        AddHandler btnContinue.Click, AddressOf ContinueToPayment
        footer.Controls.Add(btnContinue)

        Dim body As Panel
        Dim content As TableLayoutPanel
        body = CreateScrollableBody(content, New Padding(20, 14, 20, 34))

        Dim miniLogo As PictureBox = CreateLogoPictureBox(108)
        AddRow(content, miniLogo, New Padding(0, 0, 0, 2))
        AddRow(content, CreateSectionTitle("Your Cart"), New Padding(0, 0, 0, 8))

        cartItemList = CreateVerticalList()
        AddRow(content, cartItemList, New Padding(0, 0, 0, 12))

        Dim summaryCard As ModernPanel = CreateSummaryCard()
        AddRow(content, summaryCard, New Padding(0, 0, 0, 14))

        AddRow(content, CreateSectionTitle("Order Type"), New Padding(0, 0, 0, 8))
        Dim orderTypeRow As TableLayoutPanel = CreateInnerTable(2)
        orderTypeRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        orderTypeRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        btnDelivery = CreateChoiceButton("DELIVERY" & Environment.NewLine & "Delivered to your door")
        btnPickup = CreateChoiceButton("STORE PICKUP" & Environment.NewLine & "Collect from our café")
        btnDelivery.Margin = New Padding(0, 0, 6, 0)
        btnPickup.Margin = New Padding(6, 0, 0, 0)
        AddHandler btnDelivery.Click, Sub(sender As Object, e As EventArgs) SetOrderType("Delivery")
        AddHandler btnPickup.Click, Sub(sender As Object, e As EventArgs) SetOrderType("Store Pickup")
        orderTypeRow.Controls.Add(btnDelivery, 0, 0)
        orderTypeRow.Controls.Add(btnPickup, 1, 0)
        AddRow(content, orderTypeRow, New Padding(0, 0, 0, 14))

        AddRow(content, CreateSectionTitle("Customer Details"), New Padding(0, 0, 0, 8))
        Dim detailsCard As New ModernPanel With {
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .Dock = DockStyle.Fill,
            .Padding = New Padding(18),
            .CornerRadius = 22
        }
        Dim detailsTable As TableLayoutPanel = CreateInnerTable(1)

        txtCustomerName = New ModernTextBox With {.Dock = DockStyle.Fill, .PlaceholderText = "Full name", .Height = 50}
        txtPhone = New ModernTextBox With {.Dock = DockStyle.Fill, .PlaceholderText = "Phone number", .Height = 50, .NumericOnly = True, .MaxLength = 12}
        AddRow(detailsTable, CreateFieldLabel("Full Name"), New Padding(0, 0, 0, 4))
        AddRow(detailsTable, txtCustomerName, New Padding(0, 0, 0, 10))
        AddRow(detailsTable, CreateFieldLabel("Phone Number"), New Padding(0, 0, 0, 4))
        AddRow(detailsTable, txtPhone, New Padding(0, 0, 0, 10))

        deliveryFieldsPanel = CreateDeliveryFields()
        pickupFieldsPanel = CreatePickupFields()
        AddRow(detailsTable, deliveryFieldsPanel, New Padding(0))
        AddRow(detailsTable, pickupFieldsPanel, New Padding(0))

        detailsTable.Dock = DockStyle.Top
        detailsCard.Controls.Add(detailsTable)
        AddRow(content, detailsCard, New Padding(0, 0, 0, 12))

        Dim secureNote As Label = CreateCenteredLabel("SECURE CHECKOUT  •  Your details stay on this device only.", 8.6F, Theme.MutedText, Theme.BodyFont(8.6F), 34)
        AddRow(content, secureNote, New Padding(0))

        AttachScreenLayout(pnlOrder, header, body, footer)
    End Sub

    Private Sub BuildPaymentScreen()
        pnlPayment = CreateScreen()

        Dim header As Panel = CreateHeader("Payment", Sub() ShowScreen(pnlOrder), False)
        Dim footer As Panel = CreateStickyFooter()
        Dim btnConfirm As ModernButton = CreatePrimaryButton("CONFIRM ORDER", 58)
        btnConfirm.Dock = DockStyle.Fill
        btnConfirm.Margin = New Padding(0)
        AddHandler btnConfirm.Click, AddressOf ConfirmOrder
        footer.Controls.Add(btnConfirm)

        Dim body As Panel
        Dim content As TableLayoutPanel
        body = CreateScrollableBody(content, New Padding(20, 14, 20, 34))

        Dim logo As PictureBox = CreateLogoPictureBox(120)
        AddRow(content, logo, New Padding(0, 0, 0, 8))

        Dim totalCard As New ModernPanel With {
            .Height = 130,
            .Dock = DockStyle.Fill,
            .Padding = New Padding(20),
            .CornerRadius = 22
        }
        Dim totalTable As TableLayoutPanel = CreateInnerTable(1)
        AddRow(totalTable, CreateLabel("ORDER TOTAL", Theme.BodySemibold(9.0F), Theme.Gold, ContentAlignment.MiddleLeft, True), New Padding(0, 0, 0, 4))
        lblPaymentTotal = CreateLabel(Theme.FormatMoney(0D), Theme.HeadingFont(25.0F), Theme.Burgundy, ContentAlignment.MiddleLeft, True)
        AddRow(totalTable, lblPaymentTotal, New Padding(0, 0, 0, 2))
        AddRow(totalTable, CreateLabel("Inclusive of delivery charges when applicable", Theme.BodyFont(8.8F), Theme.MutedText, ContentAlignment.MiddleLeft, True), New Padding(0))
        totalCard.Controls.Add(totalTable)
        AddRow(content, totalCard, New Padding(0, 0, 0, 14))

        AddRow(content, CreateSectionTitle("Select Payment Method"), New Padding(0, 0, 0, 8))
        btnCash = CreateChoiceButton("CASH ON DELIVERY" & Environment.NewLine & "Pay when your order arrives")
        btnCard = CreateChoiceButton("CARD PAYMENT" & Environment.NewLine & "Secure demo card checkout")
        AddHandler btnCash.Click, Sub(sender As Object, e As EventArgs) SetPaymentMethod("Cash on Delivery")
        AddHandler btnCard.Click, Sub(sender As Object, e As EventArgs) SetPaymentMethod("Card Payment")
        AddRow(content, btnCash, New Padding(0, 0, 0, 10))
        AddRow(content, btnCard, New Padding(0, 0, 0, 12))

        cashInfoPanel = CreateInfoPanel("Cash on Delivery selected. Please keep the exact amount ready when your order arrives.")
        AddRow(content, cashInfoPanel, New Padding(0, 0, 0, 12))

        cardDetailsPanel = CreateCardDetailsPanel()
        AddRow(content, cardDetailsPanel, New Padding(0, 0, 0, 12))

        AddRow(content, CreateCenteredLabel("This is a UI demonstration. Real card details are not stored or processed.", 8.5F, Theme.MutedText, Theme.BodyFont(8.5F), 42), New Padding(10, 0, 10, 0))

        AttachScreenLayout(pnlPayment, header, body, footer)
    End Sub

    Private Sub BuildConfirmationScreen()
        pnlConfirmation = CreateScreen()

        Dim confirmationBack As Action = Sub()
                                               ClearCompletedOrder()
                                               ShowScreen(pnlMenu)
                                           End Sub
        Dim header As Panel = CreateHeader("Order Confirmed", confirmationBack, False)
        Dim body As Panel
        Dim content As TableLayoutPanel
        body = CreateScrollableBody(content, New Padding(22, 16, 22, 32))

        Dim logo As PictureBox = CreateLogoPictureBox(130)
        AddRow(content, logo, New Padding(0, 0, 0, 4))

        Dim checkCircle As New ModernPanel With {
            .Width = 130,
            .Height = 130,
            .Anchor = AnchorStyles.None,
            .SurfaceColor = Theme.WarmWhite,
            .BorderColor = Theme.Gold,
            .BorderWidth = 3,
            .CornerRadius = 65,
            .Padding = New Padding(0)
        }
        Dim checkLabel As Label = CreateLabel("✓", Theme.BodyFont(48.0F, FontStyle.Bold), Theme.Success, ContentAlignment.MiddleCenter, False)
        checkLabel.Dock = DockStyle.Fill
        checkCircle.Controls.Add(checkLabel)
        AddRow(content, checkCircle, New Padding(0, 8, 0, 12))

        AddRow(content, CreateCenteredAutoLabel("Order Confirmed!", Theme.HeadingFont(24.0F), Theme.Burgundy, 10), New Padding(0, 0, 0, 4))
        AddRow(content, CreateCenteredAutoLabel("Thank you! Your purchase is complete.", Theme.BodyFont(10.3F), Theme.MutedText, 6), New Padding(0, 0, 0, 14))

        Dim summary As New ModernPanel With {
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .Dock = DockStyle.Fill,
            .Padding = New Padding(18),
            .CornerRadius = 22
        }
        Dim summaryTable As TableLayoutPanel = CreateInnerTable(2)
        summaryTable.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 46.0F))
        summaryTable.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 54.0F))
        lblConfirmationOrderNumber = AddSummaryRow(summaryTable, "Order Number")
        lblConfirmationCustomer = AddSummaryRow(summaryTable, "Customer Name")
        lblConfirmationPayment = AddSummaryRow(summaryTable, "Payment Method")
        lblConfirmationOrderType = AddSummaryRow(summaryTable, "Order Type")
        lblConfirmationTotal = AddSummaryRow(summaryTable, "Total Amount", True)
        summaryTable.Dock = DockStyle.Top
        summary.Controls.Add(summaryTable)
        AddRow(content, summary, New Padding(0, 0, 0, 12))

        Dim etaCard As New ModernPanel With {
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .Dock = DockStyle.Fill,
            .Padding = New Padding(18),
            .SurfaceColor = Theme.SurfaceTint,
            .CornerRadius = 22
        }
        Dim etaTable As TableLayoutPanel = CreateInnerTable(1)
        AddRow(etaTable, CreateLabel("ESTIMATED TIME", Theme.BodySemibold(8.8F), Theme.Gold, ContentAlignment.MiddleCenter, True), New Padding(0, 0, 0, 4))
        lblConfirmationEta = CreateLabel("Today, 6:30 PM – 6:50 PM", Theme.HeadingFont(16.0F), Theme.Burgundy, ContentAlignment.MiddleCenter, True)
        AddRow(etaTable, lblConfirmationEta, New Padding(0, 0, 0, 4))
        AddRow(etaTable, CreateLabel("We will prepare your order fresh and on time.", Theme.BodyFont(9.0F), Theme.MutedText, ContentAlignment.MiddleCenter, True), New Padding(0))
        etaTable.Dock = DockStyle.Top
        etaCard.Controls.Add(etaTable)
        AddRow(content, etaCard, New Padding(0, 0, 0, 16))

        Dim btnMainMenu As ModernButton = CreatePrimaryButton("MAIN MENU", 56)
        AddHandler btnMainMenu.Click, Sub(sender As Object, e As EventArgs)
                                                ClearCompletedOrder()
                                                ShowScreen(pnlMenu)
                                            End Sub
        AddRow(content, btnMainMenu, New Padding(0, 0, 0, 10))

        Dim btnNewOrder As ModernButton = CreateOutlineButton("NEW ORDER", 54)
        AddHandler btnNewOrder.Click, Sub(sender As Object, e As EventArgs)
                                                ResetApplication()
                                                ShowScreen(pnlWelcome)
                                            End Sub
        AddRow(content, btnNewOrder, New Padding(0))

        AttachScreenLayout(pnlConfirmation, header, body, Nothing)
    End Sub

#End Region

#Region "Reusable UI factories"

    Private Function CreateScreen() As Panel
        Return New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Theme.Cream,
            .Visible = False
        }
    End Function

    Private Sub AttachScreenLayout(screen As Panel, header As Panel, body As Panel, footer As Panel)
        screen.Controls.Clear()

        Dim rowCount As Integer = 1
        If header IsNot Nothing Then rowCount += 1
        If footer IsNot Nothing Then rowCount += 1

        Dim shell As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = rowCount,
            .BackColor = Theme.Cream,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        shell.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))

        Dim rowIndex As Integer = 0
        If header IsNot Nothing Then
            header.Dock = DockStyle.Fill
            header.Margin = New Padding(0)
            shell.RowStyles.Add(New RowStyle(SizeType.Absolute, CSng(header.Height)))
            shell.Controls.Add(header, 0, rowIndex)
            rowIndex += 1
        End If

        body.Dock = DockStyle.Fill
        body.Margin = New Padding(0)
        shell.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        shell.Controls.Add(body, 0, rowIndex)
        rowIndex += 1

        If footer IsNot Nothing Then
            footer.Dock = DockStyle.Fill
            footer.Margin = New Padding(0)
            shell.RowStyles.Add(New RowStyle(SizeType.Absolute, CSng(footer.Height)))
            shell.Controls.Add(footer, 0, rowIndex)
        End If

        screen.Controls.Add(shell)
    End Sub

    Private Function CreateHeader(title As String, backAction As Action, showCart As Boolean) As Panel
        'Use a slightly taller header so large serif titles remain fully visible
        'at Windows display scaling values such as 125% and 150%.
        Dim header As New Panel With {
            .Dock = DockStyle.Fill,
            .Height = 96,
            .MinimumSize = New Size(0, 96),
            .BackColor = Theme.WarmWhite,
            .Padding = New Padding(14, 10, 14, 10),
            .Margin = New Padding(0)
        }

        Dim table As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 3,
            .RowCount = 1,
            .BackColor = Color.Transparent,
            .Margin = New Padding(0)
        }
        Dim sideWidth As Single = If(showCart, 108.0F, 58.0F)
        table.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, sideWidth))
        table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        table.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, sideWidth))

        Dim backButton As ModernButton = CreateOutlineButton("‹", 46)
        backButton.Font = New Font("Segoe UI Symbol", 24.0F, FontStyle.Regular)
        backButton.Width = 46
        backButton.Height = 46
        backButton.Dock = DockStyle.None
        backButton.Anchor = AnchorStyles.Left
        backButton.Margin = New Padding(0)
        backButton.CornerRadius = 23
        AddHandler backButton.Click, Sub(sender As Object, e As EventArgs) backAction()

        Dim titleSize As Single = If(title.Length > 13, 16.5F, 18.5F)
        Dim titleLabel As Label = CreateLabel(title, Theme.HeadingFont(titleSize), Theme.Burgundy, ContentAlignment.MiddleCenter, False)
        titleLabel.Dock = DockStyle.Fill
        titleLabel.MinimumSize = New Size(0, 58)
        titleLabel.Padding = New Padding(0, 2, 0, 0)
        titleLabel.AutoEllipsis = True

        table.Controls.Add(backButton, 0, 0)
        table.Controls.Add(titleLabel, 1, 0)

        If showCart Then
            Dim cartButton As ModernButton = CreatePrimaryButton("CART 0", 46)
            cartButton.Font = Theme.BodySemibold(9.0F)
            cartButton.CornerRadius = 23
            cartButton.Dock = DockStyle.Fill
            cartButton.Margin = New Padding(6, 0, 0, 0)
            AddHandler cartButton.Click, Sub(sender As Object, e As EventArgs)
                                             RefreshCart()
                                             ShowScreen(pnlOrder)
                                         End Sub
            CartButtons.Add(cartButton)
            table.Controls.Add(cartButton, 2, 0)
        Else
            Dim spacer As New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.Transparent}
            table.Controls.Add(spacer, 2, 0)
        End If

        Dim line As New Panel With {.Dock = DockStyle.Bottom, .Height = 1, .BackColor = Theme.Border}
        header.Controls.Add(table)
        header.Controls.Add(line)
        Return header
    End Function

    Private Function CreateStickyFooter() As Panel
        Return New Panel With {
            .Dock = DockStyle.Fill,
            .Height = 82,
            .BackColor = Theme.WarmWhite,
            .Padding = New Padding(18, 10, 18, 10),
            .Margin = New Padding(0)
        }
    End Function

    Private Function CreateScrollableBody(ByRef content As TableLayoutPanel, padding As Padding) As Panel
        Dim body As New Panel With {
            .Dock = DockStyle.Fill,
            .AutoScroll = True,
            .BackColor = Theme.Cream,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }

        content = New TableLayoutPanel With {
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .ColumnCount = 1,
            .RowCount = 0,
            .GrowStyle = TableLayoutPanelGrowStyle.AddRows,
            .BackColor = Theme.Cream,
            .Padding = padding,
            .Margin = New Padding(0)
        }
        content.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        body.Controls.Add(content)
        Return body
    End Function

    Private Shared Function CreateInnerTable(columnCount As Integer) As TableLayoutPanel
        Return New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .ColumnCount = columnCount,
            .RowCount = 0,
            .GrowStyle = TableLayoutPanelGrowStyle.AddRows,
            .BackColor = Color.Transparent,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
    End Function

    Private Shared Function CreateVerticalList() As TableLayoutPanel
        Dim list As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .ColumnCount = 1,
            .RowCount = 0,
            .GrowStyle = TableLayoutPanelGrowStyle.AddRows,
            .BackColor = Color.Transparent,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        list.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        Return list
    End Function

    Private Shared Sub AddRow(table As TableLayoutPanel, control As Control, margin As Padding)
        Dim row As Integer = table.RowCount
        table.RowCount += 1
        table.RowStyles.Add(New RowStyle(SizeType.AutoSize))

        'Keep intentionally fixed-size centred controls (for example the circular
        'confirmation tick) at their requested size. Other rows fill the width.
        If control.Dock = DockStyle.None AndAlso control.Anchor = AnchorStyles.None Then
            control.Anchor = AnchorStyles.None
        Else
            control.Dock = DockStyle.Fill
        End If

        control.Margin = margin
        table.Controls.Add(control, 0, row)
        If table.ColumnCount > 1 Then
            table.SetColumnSpan(control, table.ColumnCount)
        End If
    End Sub

    Private Function CreateLogoPictureBox(height As Integer) As PictureBox
        Return New PictureBox With {
            .Height = height,
            .Dock = DockStyle.Fill,
            .SizeMode = PictureBoxSizeMode.Zoom,
            .BackColor = Color.Transparent,
            .Image = GetCachedImage(Theme.AssetPath("Resources", "Brand", "VelvetCrumbLogo.png")),
            .Margin = New Padding(0)
        }
    End Function

    Private Shared Function CreateLabel(text As String, font As Font, color As Color, alignment As ContentAlignment, autoSize As Boolean) As Label
        Return New Label With {
            .Text = text,
            .Font = font,
            .ForeColor = color,
            .TextAlign = alignment,
            .AutoSize = autoSize,
            .BackColor = Color.Transparent,
            .UseMnemonic = False,
            .Margin = New Padding(0)
        }
    End Function

    Private Shared Function CreateCenteredLabel(text As String, size As Single, color As Color, font As Font, height As Integer) As Label
        Return New Label With {
            .Text = text,
            .Font = font,
            .ForeColor = color,
            .TextAlign = ContentAlignment.MiddleCenter,
            .AutoSize = False,
            .Height = height,
            .Dock = DockStyle.Fill,
            .BackColor = Color.Transparent,
            .UseMnemonic = False,
            .Margin = New Padding(0)
        }
    End Function

    Private Shared Function CreateCenteredAutoLabel(text As String, font As Font, color As Color, verticalPadding As Integer) As Label
        Return New Label With {
            .Text = text,
            .Font = font,
            .ForeColor = color,
            .TextAlign = ContentAlignment.MiddleCenter,
            .AutoSize = True,
            .MaximumSize = New Size(360, 0),
            .Padding = New Padding(4, verticalPadding, 4, verticalPadding),
            .Anchor = AnchorStyles.None,
            .BackColor = Color.Transparent,
            .UseMnemonic = False,
            .Margin = New Padding(0)
        }
    End Function

    Private Shared Function CreateSectionTitle(text As String) As Label
        Return New Label With {
            .Text = text,
            .Font = Theme.HeadingFont(15.5F),
            .ForeColor = Theme.DarkText,
            .TextAlign = ContentAlignment.MiddleLeft,
            .AutoSize = False,
            .Height = 38,
            .Dock = DockStyle.Fill,
            .BackColor = Color.Transparent,
            .UseMnemonic = False,
            .Margin = New Padding(0)
        }
    End Function

    Private Shared Function CreateFieldLabel(text As String) As Label
        Return New Label With {
            .Text = text,
            .Font = Theme.BodySemibold(9.2F),
            .ForeColor = Theme.DarkText,
            .AutoSize = True,
            .TextAlign = ContentAlignment.MiddleLeft,
            .BackColor = Color.Transparent,
            .UseMnemonic = False,
            .Margin = New Padding(0)
        }
    End Function

    Private Shared Function CreatePrimaryButton(text As String, height As Integer) As ModernButton
        Return New ModernButton With {
            .Text = text,
            .Height = height,
            .Dock = DockStyle.Fill,
            .FillColor = Theme.Burgundy,
            .HoverColor = Theme.BurgundyHover,
            .PressedColor = Theme.BurgundyDark,
            .ForeColor = Color.White,
            .BorderWidth = 1,
            .BorderColor = Theme.Gold,
            .CornerRadius = 20,
            .Font = Theme.BodySemibold(10.5F),
            .Margin = New Padding(0)
        }
    End Function

    Private Shared Function CreateOutlineButton(text As String, height As Integer) As ModernButton
        Return New ModernButton With {
            .Text = text,
            .Height = height,
            .Dock = DockStyle.Fill,
            .FillColor = Theme.WarmWhite,
            .HoverColor = Theme.SurfaceTint,
            .PressedColor = Theme.GoldSoft,
            .ForeColor = Theme.Burgundy,
            .BorderWidth = 1,
            .BorderColor = Theme.GoldSoft,
            .CornerRadius = 18,
            .Font = Theme.BodySemibold(9.5F),
            .Margin = New Padding(0)
        }
    End Function

    Private Shared Function CreateChoiceButton(text As String) As ModernButton
        Return New ModernButton With {
            .Text = text,
            .Height = 78,
            .Dock = DockStyle.Fill,
            .FillColor = Theme.WarmWhite,
            .HoverColor = Theme.SurfaceTint,
            .PressedColor = Theme.GoldSoft,
            .ForeColor = Theme.DarkText,
            .BorderWidth = 1,
            .BorderColor = Theme.Border,
            .CornerRadius = 20,
            .Font = Theme.BodySemibold(9.2F),
            .Margin = New Padding(0)
        }
    End Function

    Private Shared Function CreateComboBox() As ComboBox
        Dim combo As New ComboBox With {
            .Dock = DockStyle.Fill,
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .FlatStyle = FlatStyle.Flat,
            .Font = Theme.BodyFont(10.0F),
            .BackColor = Theme.WarmWhite,
            .ForeColor = Theme.DarkText,
            .Height = 42,
            .Margin = New Padding(0)
        }
        Return combo
    End Function

    Private Shared Function CreateTag(text As String) As ModernButton
        Dim tag As ModernButton = CreateOutlineButton(text, 38)
        tag.Enabled = False
        tag.ForeColor = Theme.Gold
        tag.Font = Theme.BodySemibold(7.8F)
        tag.Margin = New Padding(4)
        Return tag
    End Function

    Private Function CreateCategoryCard(initials As String, title As String, description As String, category As String) As ModernPanel
        Dim card As New ModernPanel With {
            .Height = 98,
            .Dock = DockStyle.Fill,
            .Padding = New Padding(12),
            .CornerRadius = 22,
            .Cursor = Cursors.Hand
        }
        Dim table As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 3,
            .RowCount = 1,
            .BackColor = Color.Transparent,
            .Margin = New Padding(0)
        }
        table.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 68.0F))
        table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        table.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 42.0F))

        Dim iconBox As New ModernPanel With {
            .Width = 56,
            .Height = 56,
            .Anchor = AnchorStyles.None,
            .SurfaceColor = Theme.SurfaceTint,
            .BorderColor = Theme.GoldSoft,
            .CornerRadius = 18,
            .Padding = New Padding(0)
        }
        Dim iconLabel As Label = CreateLabel(initials, Theme.HeadingFont(11.0F), Theme.Burgundy, ContentAlignment.MiddleCenter, False)
        iconLabel.Dock = DockStyle.Fill
        iconBox.Controls.Add(iconLabel)

        Dim textTable As TableLayoutPanel = CreateInnerTable(1)
        Dim titleLabel As Label = CreateLabel(title, Theme.HeadingFont(13.0F), Theme.DarkText, ContentAlignment.BottomLeft, False)
        titleLabel.Height = 34
        Dim descLabel As Label = CreateLabel(description, Theme.BodyFont(9.0F), Theme.MutedText, ContentAlignment.TopLeft, False)
        descLabel.Height = 32
        AddRow(textTable, titleLabel, New Padding(0))
        AddRow(textTable, descLabel, New Padding(0))

        Dim arrow As ModernButton = CreateOutlineButton("›", 40)
        arrow.Width = 40
        arrow.Anchor = AnchorStyles.None
        arrow.CornerRadius = 20
        arrow.Font = Theme.HeadingFont(19.0F)

        table.Controls.Add(iconBox, 0, 0)
        table.Controls.Add(textTable, 1, 0)
        table.Controls.Add(arrow, 2, 0)
        card.Controls.Add(table)

        Dim clickAction As EventHandler = Sub(sender As Object, e As EventArgs) DisplayProducts(category)
        WireClickRecursive(card, clickAction)
        Return card
    End Function

    Private Shared Sub WireClickRecursive(control As Control, handler As EventHandler)
        AddHandler control.Click, handler
        control.Cursor = Cursors.Hand
        For Each child As Control In control.Controls
            WireClickRecursive(child, handler)
        Next
    End Sub

    Private Function CreateProductCard(product As Product) As ModernPanel
        Dim card As New ModernPanel With {
            .Height = 132,
            .Dock = DockStyle.Fill,
            .Padding = New Padding(12),
            .CornerRadius = 22,
            .Cursor = Cursors.Hand
        }
        Dim table As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 3,
            .RowCount = 1,
            .BackColor = Color.Transparent,
            .Margin = New Padding(0)
        }
        table.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 116.0F))
        table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        table.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 88.0F))

        Dim imageFrame As New ImageFrame With {
            .Dock = DockStyle.Fill,
            .DisplayImage = GetProductImage(product),
            .PlaceholderTitle = "ADD PHOTO",
            .CropImage = True,
            .CornerRadius = 17,
            .Margin = New Padding(0, 0, 10, 0)
        }

        Dim details As TableLayoutPanel = CreateInnerTable(1)
        Dim nameLabel As Label = CreateLabel(product.Name, Theme.BodySemibold(10.8F), Theme.DarkText, ContentAlignment.BottomLeft, False)
        nameLabel.Height = 36
        Dim categoryLabel As Label = CreateLabel(product.Category, Theme.BodyFont(8.8F), Theme.MutedText, ContentAlignment.MiddleLeft, False)
        categoryLabel.Height = 26
        Dim priceLabel As Label = CreateLabel(Theme.FormatMoney(product.Price), Theme.BodySemibold(11.0F), Theme.Burgundy, ContentAlignment.TopLeft, False)
        priceLabel.Height = 30
        AddRow(details, nameLabel, New Padding(0))
        AddRow(details, categoryLabel, New Padding(0))
        AddRow(details, priceLabel, New Padding(0))

        Dim viewButton As ModernButton = CreatePrimaryButton("VIEW", 46)
        viewButton.Anchor = AnchorStyles.None
        viewButton.Width = 82
        viewButton.Font = Theme.BodySemibold(9.0F)

        table.Controls.Add(imageFrame, 0, 0)
        table.Controls.Add(details, 1, 0)
        table.Controls.Add(viewButton, 2, 0)
        card.Controls.Add(table)

        Dim action As EventHandler = Sub(sender As Object, e As EventArgs)
                                         SelectedProduct = product
                                         ProductQuantity = 1
                                         LoadSelectedProduct()
                                         ShowScreen(pnlProduct)
                                     End Sub
        WireClickRecursive(card, action)
        Return card
    End Function

    Private Function CreateQuantityBox() As ModernPanel
        Dim box As New ModernPanel With {
            .Height = 58,
            .Dock = DockStyle.Fill,
            .Anchor = AnchorStyles.None,
            .Padding = New Padding(5),
            .SurfaceColor = Theme.WarmWhite,
            .CornerRadius = 20
        }
        Dim table As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 3,
            .RowCount = 1,
            .BackColor = Color.Transparent,
            .Margin = New Padding(0)
        }
        table.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 42.0F))
        table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        table.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 42.0F))

        Dim minusButton As ModernButton = CreatePrimaryButton("−", 40)
        minusButton.Font = Theme.BodySemibold(18.0F)
        minusButton.CornerRadius = 18
        minusButton.Margin = New Padding(0)
        lblProductQuantity = CreateLabel("1", Theme.BodySemibold(13.0F), Theme.DarkText, ContentAlignment.MiddleCenter, False)
        lblProductQuantity.Dock = DockStyle.Fill
        Dim plusButton As ModernButton = CreatePrimaryButton("+", 40)
        plusButton.Font = Theme.BodySemibold(16.0F)
        plusButton.CornerRadius = 18
        plusButton.Margin = New Padding(0)
        AddHandler minusButton.Click, Sub(sender As Object, e As EventArgs)
                                          ProductQuantity = Math.Max(1, ProductQuantity - 1)
                                          UpdateProductQuantityDisplay()
                                      End Sub
        AddHandler plusButton.Click, Sub(sender As Object, e As EventArgs)
                                         ProductQuantity += 1
                                         UpdateProductQuantityDisplay()
                                     End Sub
        table.Controls.Add(minusButton, 0, 0)
        table.Controls.Add(lblProductQuantity, 1, 0)
        table.Controls.Add(plusButton, 2, 0)
        box.Controls.Add(table)
        Return box
    End Function

    Private Function CreateSummaryCard() As ModernPanel
        Dim card As New ModernPanel With {
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .Dock = DockStyle.Fill,
            .Padding = New Padding(18),
            .CornerRadius = 22,
            .SurfaceColor = Theme.SurfaceTint
        }
        Dim table As TableLayoutPanel = CreateInnerTable(2)
        table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 58.0F))
        table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 42.0F))

        AddSummaryValueRow(table, "Subtotal", lblSubtotal)
        AddSummaryValueRow(table, "Delivery Fee", lblDeliveryFee)
        AddSummaryValueRow(table, "Total", lblGrandTotal, True)

        table.Dock = DockStyle.Top
        card.Controls.Add(table)
        Return card
    End Function

    Private Sub AddSummaryValueRow(table As TableLayoutPanel, title As String, ByRef valueLabel As Label, Optional emphasized As Boolean = False)
        Dim row As Integer = table.RowCount
        table.RowCount += 1
        table.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Dim titleLabel As Label = CreateLabel(title,
                                               If(emphasized, Theme.HeadingFont(13.0F), Theme.BodyFont(10.0F)),
                                               Theme.DarkText,
                                               ContentAlignment.MiddleLeft,
                                               False)
        titleLabel.Height = If(emphasized, 38, 32)
        valueLabel = CreateLabel(Theme.FormatMoney(0D),
                                 If(emphasized, Theme.BodySemibold(14.0F), Theme.BodySemibold(10.5F)),
                                 If(emphasized, Theme.Burgundy, Theme.DarkText),
                                 ContentAlignment.MiddleRight,
                                 False)
        valueLabel.Height = If(emphasized, 38, 32)
        titleLabel.Dock = DockStyle.Fill
        valueLabel.Dock = DockStyle.Fill
        table.Controls.Add(titleLabel, 0, row)
        table.Controls.Add(valueLabel, 1, row)
    End Sub

    Private Function CreateDeliveryFields() As Control
        Dim container As TableLayoutPanel = CreateInnerTable(1)
        txtDeliveryAddress = New ModernTextBox With {
            .Dock = DockStyle.Fill,
            .PlaceholderText = "Delivery address",
            .Multiline = True,
            .Height = 84,
            .MaxLength = 220
        }
        AddRow(container, CreateFieldLabel("Delivery Address"), New Padding(0, 0, 0, 4))
        AddRow(container, txtDeliveryAddress, New Padding(0))
        Return container
    End Function

    Private Function CreatePickupFields() As Control
        Dim container As TableLayoutPanel = CreateInnerTable(1)
        AddRow(container, CreateFieldLabel("Pickup Date & Time"), New Padding(0, 0, 0, 4))

        Dim row As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .AutoSize = True,
            .BackColor = Color.Transparent,
            .Margin = New Padding(0)
        }
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 52.0F))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 48.0F))
        dtpPickupDate = New DateTimePicker With {
            .Dock = DockStyle.Fill,
            .Format = DateTimePickerFormat.Short,
            .MinDate = Date.Today,
            .Font = Theme.BodyFont(9.5F),
            .CalendarForeColor = Theme.DarkText,
            .CalendarMonthBackground = Theme.WarmWhite,
            .Margin = New Padding(0, 0, 6, 0),
            .Height = 38
        }
        cmbPickupTime = CreateComboBox()
        cmbPickupTime.Items.AddRange(New Object() {"09:00 AM", "10:00 AM", "11:00 AM", "12:00 PM", "01:00 PM", "02:00 PM", "03:00 PM", "04:00 PM", "05:00 PM", "06:00 PM"})
        cmbPickupTime.SelectedIndex = 0
        cmbPickupTime.Margin = New Padding(6, 0, 0, 0)
        row.Controls.Add(dtpPickupDate, 0, 0)
        row.Controls.Add(cmbPickupTime, 1, 0)
        AddRow(container, row, New Padding(0))
        Return container
    End Function

    Private Function CreateInfoPanel(message As String) As Control
        Dim panel As New ModernPanel With {
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .Dock = DockStyle.Fill,
            .Padding = New Padding(16),
            .SurfaceColor = Theme.SurfaceTint,
            .CornerRadius = 18
        }
        Dim label As Label = CreateLabel(message, Theme.BodyFont(9.2F), Theme.MutedText, ContentAlignment.MiddleLeft, True)
        label.AutoSize = True
        label.Dock = DockStyle.Fill
        label.Dock = DockStyle.Top
        panel.Controls.Add(label)
        Return panel
    End Function

    Private Function CreateCardDetailsPanel() As Control
        Dim card As New ModernPanel With {
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .Dock = DockStyle.Fill,
            .Padding = New Padding(18),
            .CornerRadius = 22
        }
        Dim table As TableLayoutPanel = CreateInnerTable(1)
        AddRow(table, CreateSectionTitle("Card Details"), New Padding(0, 0, 0, 8))

        txtCardholder = New ModernTextBox With {.Dock = DockStyle.Fill, .PlaceholderText = "Name on card", .Height = 50}
        txtCardNumber = New ModernTextBox With {.Dock = DockStyle.Fill, .PlaceholderText = "1234 5678 9012 3456", .Height = 50, .NumericOnly = True, .MaxLength = 16}
        txtCvv = New ModernTextBox With {.Dock = DockStyle.Fill, .PlaceholderText = "CVV", .Height = 50, .NumericOnly = True, .MaxLength = 3, .UseSystemPasswordChar = True}

        AddRow(table, CreateFieldLabel("Cardholder Name"), New Padding(0, 0, 0, 4))
        AddRow(table, txtCardholder, New Padding(0, 0, 0, 10))
        AddRow(table, CreateFieldLabel("Card Number"), New Padding(0, 0, 0, 4))
        AddRow(table, txtCardNumber, New Padding(0, 0, 0, 10))

        Dim expiryRow As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .AutoSize = True,
            .ColumnCount = 3,
            .RowCount = 2,
            .BackColor = Color.Transparent,
            .Margin = New Padding(0)
        }
        expiryRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 34.0F))
        expiryRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 34.0F))
        expiryRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 32.0F))
        expiryRow.Controls.Add(CreateFieldLabel("Month"), 0, 0)
        expiryRow.Controls.Add(CreateFieldLabel("Year"), 1, 0)
        expiryRow.Controls.Add(CreateFieldLabel("CVV"), 2, 0)
        cmbExpiryMonth = CreateComboBox()
        cmbExpiryMonth.Items.AddRange(Enumerable.Range(1, 12).Select(Function(value As Integer) value.ToString("00")).Cast(Of Object)().ToArray())
        cmbExpiryMonth.SelectedIndex = 0
        cmbExpiryYear = CreateComboBox()
        cmbExpiryYear.Items.AddRange(Enumerable.Range(Date.Today.Year, 12).Select(Function(value As Integer) value.ToString()).Cast(Of Object)().ToArray())
        cmbExpiryYear.SelectedIndex = 0
        cmbExpiryMonth.Margin = New Padding(0, 4, 6, 0)
        cmbExpiryYear.Margin = New Padding(6, 4, 6, 0)
        txtCvv.Margin = New Padding(6, 4, 0, 0)
        expiryRow.Controls.Add(cmbExpiryMonth, 0, 1)
        expiryRow.Controls.Add(cmbExpiryYear, 1, 1)
        expiryRow.Controls.Add(txtCvv, 2, 1)
        AddRow(table, expiryRow, New Padding(0, 0, 0, 12))

        AddRow(table, CreateFieldLabel("Accepted Card"), New Padding(0, 0, 0, 4))
        Dim cardTypeRow As TableLayoutPanel = CreateInnerTable(2)
        cardTypeRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        cardTypeRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        btnVisa = CreateOutlineButton("VISA", 46)
        btnMasterCard = CreateOutlineButton("MASTERCARD", 46)
        btnVisa.Margin = New Padding(0, 0, 6, 0)
        btnMasterCard.Margin = New Padding(6, 0, 0, 0)
        AddHandler btnVisa.Click, Sub(sender As Object, e As EventArgs) SetCardType("Visa")
        AddHandler btnMasterCard.Click, Sub(sender As Object, e As EventArgs) SetCardType("MasterCard")
        cardTypeRow.Controls.Add(btnVisa, 0, 0)
        cardTypeRow.Controls.Add(btnMasterCard, 1, 0)
        AddRow(table, cardTypeRow, New Padding(0))

        table.Dock = DockStyle.Top
        card.Controls.Add(table)
        Return card
    End Function

    Private Function AddSummaryRow(table As TableLayoutPanel, title As String, Optional emphasized As Boolean = False) As Label
        Dim row As Integer = table.RowCount
        table.RowCount += 1
        table.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Dim titleLabel As Label = CreateLabel(title, If(emphasized, Theme.HeadingFont(12.0F), Theme.BodySemibold(9.5F)), Theme.DarkText, ContentAlignment.MiddleLeft, False)
        titleLabel.Height = 38
        Dim valueLabel As Label = CreateLabel("—", If(emphasized, Theme.BodySemibold(12.0F), Theme.BodyFont(9.5F)), If(emphasized, Theme.Burgundy, Theme.DarkText), ContentAlignment.MiddleRight, False)
        valueLabel.Height = 38
        titleLabel.Dock = DockStyle.Fill
        valueLabel.Dock = DockStyle.Fill
        table.Controls.Add(titleLabel, 0, row)
        table.Controls.Add(valueLabel, 1, row)
        Return valueLabel
    End Function

#End Region

#Region "Products and menu"

    Private Sub DisplayProducts(category As String)
        If menuProductList Is Nothing Then Return
        menuProductList.SuspendLayout()
        menuProductList.Controls.Clear()
        menuProductList.RowStyles.Clear()
        menuProductList.RowCount = 0

        Dim filtered As IEnumerable(Of Product) = Products
        If Not String.IsNullOrWhiteSpace(category) Then
            filtered = Products.Where(Function(product As Product) String.Equals(product.Category, category, StringComparison.OrdinalIgnoreCase))
            lblMenuProductSection.Text = category
        Else
            lblMenuProductSection.Text = "Popular Today"
        End If

        For Each product As Product In filtered
            AddRow(menuProductList, CreateProductCard(product), New Padding(0, 0, 0, 10))
        Next
        menuProductList.ResumeLayout(True)
    End Sub

    Private Sub LoadSelectedProduct()
        If SelectedProduct Is Nothing Then Return
        productImageFrame.DisplayImage = GetProductImage(SelectedProduct)
        productImageFrame.PlaceholderTitle = SelectedProduct.Name.ToUpperInvariant()
        lblProductName.Text = SelectedProduct.Name
        lblProductCategory.Text = SelectedProduct.Category
        lblProductPrice.Text = Theme.FormatMoney(SelectedProduct.Price)
        lblProductDescription.Text = SelectedProduct.Description
        ProductQuantity = Math.Max(1, ProductQuantity)
        UpdateProductQuantityDisplay()
        ConfigureCustomizationControls()
        btnAddToCart.Text = "ADD TO CART   •   " & Theme.FormatMoney(SelectedProduct.Price * ProductQuantity)
    End Sub

    Private Sub UpdateProductQuantityDisplay()
        If lblProductQuantity Is Nothing OrElse SelectedProduct Is Nothing Then Return
        lblProductQuantity.Text = ProductQuantity.ToString()
        btnAddToCart.Text = "ADD TO CART   •   " & Theme.FormatMoney(SelectedProduct.Price * ProductQuantity)
    End Sub

    Private Sub ConfigureCustomizationControls()
        cmbOptionOne.Items.Clear()
        cmbOptionTwo.Items.Clear()
        cmbOptionThree.Items.Clear()

        Dim isCake As Boolean = String.Equals(SelectedProduct.Category, "Cakes", StringComparison.OrdinalIgnoreCase)
        Dim isBeverage As Boolean = String.Equals(SelectedProduct.Category, "Hot Coffee & Beverages", StringComparison.OrdinalIgnoreCase)

        If isCake Then
            lblOptionOneTitle.Text = "Cake Size"
            cmbOptionOne.Items.AddRange(New Object() {"Small — 6 inch", "Medium — 8 inch", "Large — 10 inch"})
            lblOptionTwoTitle.Text = "Icing"
            cmbOptionTwo.Items.AddRange(New Object() {"Chocolate", "Vanilla", "Butter Cream"})
            lblOptionThreeTitle.Text = "Finish"
            cmbOptionThree.Items.AddRange(New Object() {"Classic", "Gold Accent", "Celebration Sprinkles"})
            SetCustomizationVisibility(True, True, True, True)
        ElseIf isBeverage Then
            lblOptionOneTitle.Text = "Drink Size"
            cmbOptionOne.Items.AddRange(New Object() {"Small", "Regular", "Large"})
            lblOptionTwoTitle.Text = "Sugar"
            cmbOptionTwo.Items.AddRange(New Object() {"No Sugar", "Normal", "Extra"})
            lblOptionThreeTitle.Text = "Temperature"
            cmbOptionThree.Items.AddRange(New Object() {"Hot", "Iced"})
            SetCustomizationVisibility(True, True, True, False)
        Else
            lblOptionOneTitle.Text = "Serving Option"
            cmbOptionOne.Items.AddRange(New Object() {"Normal", "Warm"})
            SetCustomizationVisibility(True, False, False, False)
        End If

        If cmbOptionOne.Items.Count > 0 Then cmbOptionOne.SelectedIndex = 0
        If cmbOptionTwo.Items.Count > 0 Then cmbOptionTwo.SelectedIndex = 0
        If cmbOptionThree.Items.Count > 0 Then cmbOptionThree.SelectedIndex = 0
        txtCakeMessage.Text = String.Empty
    End Sub

    Private Sub SetCustomizationVisibility(showOne As Boolean, showTwo As Boolean, showThree As Boolean, showMessage As Boolean)
        lblOptionOneTitle.Visible = showOne
        cmbOptionOne.Visible = showOne
        lblOptionTwoTitle.Visible = showTwo
        cmbOptionTwo.Visible = showTwo
        lblOptionThreeTitle.Visible = showThree
        cmbOptionThree.Visible = showThree
        lblCakeMessage.Visible = showMessage
        txtCakeMessage.Visible = showMessage
    End Sub

    Private Sub NavigateProduct(direction As Integer)
        If SelectedProduct Is Nothing Then Return
        Dim index As Integer = Products.FindIndex(Function(product As Product) product.Id = SelectedProduct.Id)
        index = (index + direction + Products.Count) Mod Products.Count
        SelectedProduct = Products(index)
        ProductQuantity = 1
        LoadSelectedProduct()
    End Sub

    Private Sub ShowIngredients(sender As Object, e As EventArgs)
        If SelectedProduct Is Nothing Then Return
        MessageBox.Show(SelectedProduct.Ingredients, SelectedProduct.Name & " — Ingredients", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub ShowReviews(sender As Object, e As EventArgs)
        If SelectedProduct Is Nothing Then Return
        Dim reviews As String =
            "★★★★★  Fresh, soft and beautifully prepared." & Environment.NewLine & Environment.NewLine &
            "★★★★★  Excellent flavour and lovely packaging." & Environment.NewLine & Environment.NewLine &
            "★★★★☆  One of my favourite bakery orders."
        MessageBox.Show(reviews, SelectedProduct.Name & " — Reviews", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub ShareProduct(sender As Object, e As EventArgs)
        If SelectedProduct Is Nothing Then Return
        Dim shareText As String = SelectedProduct.Name & " — " & Theme.FormatMoney(SelectedProduct.Price) & Environment.NewLine & "The Velvet Crumb & Café"
        Try
            Clipboard.SetText(shareText)
            MessageBox.Show("Product details copied to the clipboard.", "Share", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("The product details could not be copied.", "Share", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub AddSelectedProductToCart(sender As Object, e As EventArgs)
        If SelectedProduct Is Nothing Then Return
        Dim customization As String = BuildCustomizationText()
        Dim existing As CartItem = CartItems.FirstOrDefault(Function(item As CartItem)
                                                                Return item.Product.Id = SelectedProduct.Id AndAlso
                                                                       String.Equals(item.Customization, customization, StringComparison.Ordinal)
                                                            End Function)
        If existing IsNot Nothing Then
            existing.Quantity += ProductQuantity
        Else
            CartItems.Add(New CartItem With {
                .Product = SelectedProduct,
                .Quantity = ProductQuantity,
                .Customization = customization
            })
        End If

        RefreshCartCount()
        RefreshCart()
        Dim answer As DialogResult = MessageBox.Show("Added to your cart." & Environment.NewLine & Environment.NewLine & "Open your order now?", "Cart Updated", MessageBoxButtons.YesNo, MessageBoxIcon.Information)
        If answer = DialogResult.Yes Then
            ShowScreen(pnlOrder)
        Else
            ShowScreen(pnlMenu)
        End If
    End Sub

    Private Function BuildCustomizationText() As String
        Dim parts As New List(Of String)()
        If cmbOptionOne.Visible AndAlso cmbOptionOne.SelectedItem IsNot Nothing Then parts.Add(lblOptionOneTitle.Text & ": " & cmbOptionOne.SelectedItem.ToString())
        If cmbOptionTwo.Visible AndAlso cmbOptionTwo.SelectedItem IsNot Nothing Then parts.Add(lblOptionTwoTitle.Text & ": " & cmbOptionTwo.SelectedItem.ToString())
        If cmbOptionThree.Visible AndAlso cmbOptionThree.SelectedItem IsNot Nothing Then parts.Add(lblOptionThreeTitle.Text & ": " & cmbOptionThree.SelectedItem.ToString())
        If txtCakeMessage.Visible AndAlso Not String.IsNullOrWhiteSpace(txtCakeMessage.Text) Then parts.Add("Message: " & txtCakeMessage.Text.Trim())
        Return String.Join("  •  ", parts)
    End Function

#End Region

#Region "Cart and checkout"

    Private Sub RefreshCart()
        If cartItemList Is Nothing Then Return
        cartItemList.SuspendLayout()
        cartItemList.Controls.Clear()
        cartItemList.RowStyles.Clear()
        cartItemList.RowCount = 0

        If CartItems.Count = 0 Then
            Dim emptyCard As New ModernPanel With {
                .Height = 150,
                .Dock = DockStyle.Fill,
                .Padding = New Padding(20),
                .CornerRadius = 22,
                .SurfaceColor = Theme.SurfaceTint
            }
            Dim emptyLabel As Label = CreateCenteredLabel("YOUR CART IS EMPTY" & Environment.NewLine & "Add a delicious item from the menu.", 10.0F, Theme.MutedText, Theme.BodySemibold(10.0F), 110)
            emptyLabel.Dock = DockStyle.Fill
            emptyCard.Controls.Add(emptyLabel)
            AddRow(cartItemList, emptyCard, New Padding(0))
        Else
            For Each item As CartItem In CartItems.ToList()
                AddRow(cartItemList, CreateCartItemCard(item), New Padding(0, 0, 0, 10))
            Next
        End If
        cartItemList.ResumeLayout(True)
        UpdateTotals()
    End Sub

    Private Function CreateCartItemCard(item As CartItem) As ModernPanel
        Dim currentItem As CartItem = item
        Dim card As New ModernPanel With {
            .Height = 170,
            .Dock = DockStyle.Fill,
            .Padding = New Padding(12),
            .CornerRadius = 22
        }
        Dim table As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 3,
            .RowCount = 2,
            .BackColor = Color.Transparent,
            .Margin = New Padding(0)
        }
        table.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 112.0F))
        table.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        table.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 92.0F))
        table.RowStyles.Add(New RowStyle(SizeType.Percent, 68.0F))
        table.RowStyles.Add(New RowStyle(SizeType.Percent, 32.0F))

        Dim image As New ImageFrame With {
            .Dock = DockStyle.Fill,
            .DisplayImage = GetProductImage(item.Product),
            .PlaceholderTitle = "PHOTO",
            .CornerRadius = 16,
            .Margin = New Padding(0, 0, 10, 0)
        }
        table.Controls.Add(image, 0, 0)
        table.SetRowSpan(image, 2)

        Dim nameLabel As Label = CreateLabel(item.Product.Name, Theme.BodySemibold(10.6F), Theme.DarkText, ContentAlignment.MiddleLeft, False)
        nameLabel.Dock = DockStyle.Fill
        nameLabel.AutoEllipsis = False
        Dim customizationLabel As Label = CreateLabel(If(String.IsNullOrWhiteSpace(item.Customization), "Standard selection", item.Customization), Theme.BodyFont(8.2F), Theme.MutedText, ContentAlignment.TopLeft, False)
        customizationLabel.Dock = DockStyle.Fill
        customizationLabel.AutoEllipsis = True
        table.Controls.Add(nameLabel, 1, 0)
        table.Controls.Add(customizationLabel, 1, 1)

        Dim rightTop As TableLayoutPanel = CreateInnerTable(1)
        Dim removeButton As ModernButton = CreateOutlineButton("×", 34)
        removeButton.Font = Theme.BodySemibold(14.0F)
        removeButton.Width = 38
        removeButton.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        removeButton.CornerRadius = 17
        AddHandler removeButton.Click, Sub(sender As Object, e As EventArgs)
                                           CartItems.Remove(currentItem)
                                           RefreshCartCount()
                                           RefreshCart()
                                       End Sub
        Dim linePrice As Label = CreateLabel(Theme.FormatMoney(item.LineTotal), Theme.BodySemibold(10.5F), Theme.Burgundy, ContentAlignment.BottomRight, False)
        linePrice.Height = 34
        AddRow(rightTop, removeButton, New Padding(0, 0, 0, 2))
        AddRow(rightTop, linePrice, New Padding(0))
        table.Controls.Add(rightTop, 2, 0)

        Dim quantityPanel As New ModernPanel With {
            .Height = 42,
            .Dock = DockStyle.Fill,
            .Padding = New Padding(4),
            .CornerRadius = 17,
            .SurfaceColor = Theme.WarmWhite
        }
        Dim quantityTable As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 3,
            .RowCount = 1,
            .BackColor = Color.Transparent,
            .Margin = New Padding(0)
        }
        quantityTable.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 30.0F))
        quantityTable.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        quantityTable.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 30.0F))
        Dim minus As ModernButton = CreateOutlineButton("−", 30)
        minus.Font = Theme.BodySemibold(12.0F)
        minus.CornerRadius = 13
        Dim number As Label = CreateLabel(item.Quantity.ToString(), Theme.BodySemibold(10.0F), Theme.DarkText, ContentAlignment.MiddleCenter, False)
        number.Dock = DockStyle.Fill
        Dim plus As ModernButton = CreateOutlineButton("+", 30)
        plus.Font = Theme.BodySemibold(11.0F)
        plus.CornerRadius = 13
        AddHandler minus.Click, Sub(sender As Object, e As EventArgs)
                                    currentItem.Quantity -= 1
                                    If currentItem.Quantity <= 0 Then CartItems.Remove(currentItem)
                                    RefreshCartCount()
                                    RefreshCart()
                                End Sub
        AddHandler plus.Click, Sub(sender As Object, e As EventArgs)
                                   currentItem.Quantity += 1
                                   RefreshCartCount()
                                   RefreshCart()
                               End Sub
        quantityTable.Controls.Add(minus, 0, 0)
        quantityTable.Controls.Add(number, 1, 0)
        quantityTable.Controls.Add(plus, 2, 0)
        quantityPanel.Controls.Add(quantityTable)
        table.Controls.Add(quantityPanel, 2, 1)

        card.Controls.Add(table)
        Return card
    End Function

    Private Sub SetOrderType(orderType As String)
        CurrentOrderType = orderType
        Dim deliverySelected As Boolean = String.Equals(orderType, "Delivery", StringComparison.OrdinalIgnoreCase)
        ApplySelectedStyle(btnDelivery, deliverySelected)
        ApplySelectedStyle(btnPickup, Not deliverySelected)
        If deliveryFieldsPanel IsNot Nothing Then deliveryFieldsPanel.Visible = deliverySelected
        If pickupFieldsPanel IsNot Nothing Then pickupFieldsPanel.Visible = Not deliverySelected
        UpdateTotals()
    End Sub

    Private Sub ContinueToPayment(sender As Object, e As EventArgs)
        If CartItems.Count = 0 Then
            MessageBox.Show("Your cart is empty. Please add at least one product.", "Cart Empty", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            ShowScreen(pnlMenu)
            Return
        End If

        If Not ValidateCustomerDetails() Then Return
        lblPaymentTotal.Text = Theme.FormatMoney(CalculateGrandTotal())
        ShowScreen(pnlPayment)
    End Sub

    Private Function ValidateCustomerDetails() As Boolean
        If String.IsNullOrWhiteSpace(txtCustomerName.Text) Then
            ShowValidation("Please enter your full name.", txtCustomerName)
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtPhone.Text) OrElse txtPhone.Text.Trim().Length < 9 Then
            ShowValidation("Please enter a valid phone number.", txtPhone)
            Return False
        End If
        If CurrentOrderType = "Delivery" AndAlso String.IsNullOrWhiteSpace(txtDeliveryAddress.Text) Then
            ShowValidation("Please enter your delivery address.", txtDeliveryAddress)
            Return False
        End If
        If CurrentOrderType = "Store Pickup" AndAlso cmbPickupTime.SelectedIndex < 0 Then
            MessageBox.Show("Please select a pickup time.", "Pickup Details", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

    Private Shared Sub ShowValidation(message As String, control As ModernTextBox)
        MessageBox.Show(message, "Required Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        control.SelectAllText()
    End Sub

    Private Sub UpdateTotals()
        If lblSubtotal Is Nothing Then Return
        lblSubtotal.Text = Theme.FormatMoney(CalculateSubtotal())
        lblDeliveryFee.Text = Theme.FormatMoney(CalculateDeliveryCharge())
        lblGrandTotal.Text = Theme.FormatMoney(CalculateGrandTotal())
        If lblPaymentTotal IsNot Nothing Then lblPaymentTotal.Text = Theme.FormatMoney(CalculateGrandTotal())
    End Sub

    Private Function CalculateSubtotal() As Decimal
        Return CartItems.Sum(Function(item As CartItem) item.LineTotal)
    End Function

    Private Function CalculateDeliveryCharge() As Decimal
        If CartItems.Count = 0 Then Return 0D
        Return If(CurrentOrderType = "Delivery", DeliveryFee, 0D)
    End Function

    Private Function CalculateGrandTotal() As Decimal
        Return CalculateSubtotal() + CalculateDeliveryCharge()
    End Function

    Private Sub RefreshCartCount()
        Dim count As Integer = CartItems.Sum(Function(item As CartItem) item.Quantity)
        For Each button As ModernButton In CartButtons
            button.Text = "CART " & count.ToString()
        Next
    End Sub

#End Region

#Region "Payment and confirmation"

    Private Sub SetPaymentMethod(method As String)
        CurrentPaymentMethod = method
        Dim cashSelected As Boolean = String.Equals(method, "Cash on Delivery", StringComparison.OrdinalIgnoreCase)
        ApplySelectedStyle(btnCash, cashSelected)
        ApplySelectedStyle(btnCard, Not cashSelected)
        If cashInfoPanel IsNot Nothing Then cashInfoPanel.Visible = cashSelected
        If cardDetailsPanel IsNot Nothing Then cardDetailsPanel.Visible = Not cashSelected
        SetCardType(CurrentCardType)
    End Sub

    Private Sub SetCardType(cardType As String)
        CurrentCardType = cardType
        ApplySelectedStyle(btnVisa, String.Equals(cardType, "Visa", StringComparison.OrdinalIgnoreCase))
        ApplySelectedStyle(btnMasterCard, String.Equals(cardType, "MasterCard", StringComparison.OrdinalIgnoreCase))
    End Sub

    Private Shared Sub ApplySelectedStyle(button As ModernButton, selected As Boolean)
        If button Is Nothing Then Return
        If selected Then
            button.FillColor = Theme.SurfaceTint
            button.HoverColor = Theme.SurfaceTint
            button.PressedColor = Theme.GoldSoft
            button.BorderColor = Theme.Burgundy
            button.BorderWidth = 2
            button.ForeColor = Theme.Burgundy
        Else
            button.FillColor = Theme.WarmWhite
            button.HoverColor = Theme.SurfaceTint
            button.PressedColor = Theme.GoldSoft
            button.BorderColor = Theme.Border
            button.BorderWidth = 1
            button.ForeColor = Theme.DarkText
        End If
    End Sub

    Private Sub ConfirmOrder(sender As Object, e As EventArgs)
        If Not ValidatePaymentDetails() Then Return
        CurrentOrderNumber = "TVC-" & Date.Today.Year.ToString() & "-" & Random.Shared.Next(1000, 9999).ToString()
        PopulateConfirmation()
        ShowScreen(pnlConfirmation)
    End Sub

    Private Function ValidatePaymentDetails() As Boolean
        If CurrentPaymentMethod = "Cash on Delivery" Then Return True

        If String.IsNullOrWhiteSpace(txtCardholder.Text) Then
            ShowValidation("Please enter the cardholder name.", txtCardholder)
            Return False
        End If
        Dim cardNumber As String = New String(txtCardNumber.Text.Where(Function(character As Char) Char.IsDigit(character)).ToArray())
        If cardNumber.Length <> 16 Then
            ShowValidation("Card number must contain exactly 16 digits.", txtCardNumber)
            Return False
        End If
        If txtCvv.Text.Trim().Length <> 3 Then
            ShowValidation("CVV must contain exactly 3 digits.", txtCvv)
            Return False
        End If
        If cmbExpiryMonth.SelectedIndex < 0 OrElse cmbExpiryYear.SelectedIndex < 0 Then
            MessageBox.Show("Please select the card expiry month and year.", "Card Details", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

    Private Sub PopulateConfirmation()
        lblConfirmationOrderNumber.Text = "#" & CurrentOrderNumber
        lblConfirmationCustomer.Text = txtCustomerName.Text.Trim()
        lblConfirmationPayment.Text = If(CurrentPaymentMethod = "Card Payment", CurrentCardType & " card", CurrentPaymentMethod)
        lblConfirmationOrderType.Text = CurrentOrderType
        lblConfirmationTotal.Text = Theme.FormatMoney(CalculateGrandTotal())

        If CurrentOrderType = "Delivery" Then
            Dim fromTime As DateTime = DateTime.Now.AddMinutes(35)
            Dim toTime As DateTime = fromTime.AddMinutes(20)
            lblConfirmationEta.Text = "Today, " & fromTime.ToString("h:mm tt") & " – " & toTime.ToString("h:mm tt")
        Else
            lblConfirmationEta.Text = dtpPickupDate.Value.ToString("ddd, dd MMM") & " at " & cmbPickupTime.Text
        End If
    End Sub

#End Region

#Region "Navigation, state and assets"

    Private Sub ShowScreen(screen As Panel)
        For Each panel As Panel In New Panel() {pnlWelcome, pnlMenu, pnlProduct, pnlOrder, pnlPayment, pnlConfirmation}
            If panel IsNot Nothing Then panel.Visible = False
        Next
        screen.Visible = True
        screen.BringToFront()
        ResetScrollPosition(screen)
        If screen Is pnlOrder Then RefreshCart()
        If screen Is pnlMenu Then DisplayProducts(Nothing)
    End Sub

    Private Shared Sub ResetScrollPosition(parent As Control)
        For Each child As Control In parent.Controls
            Dim scrollable As ScrollableControl = TryCast(child, ScrollableControl)
            If scrollable IsNot Nothing AndAlso scrollable.AutoScroll Then
                scrollable.AutoScrollPosition = New Point(0, 0)
            End If
            If child.HasChildren Then ResetScrollPosition(child)
        Next
    End Sub

    Private Sub ClearCompletedOrder()
        CartItems.Clear()
        RefreshCartCount()
        RefreshCart()
    End Sub

    Private Sub ResetApplication()
        CartItems.Clear()
        SelectedProduct = Products(0)
        ProductQuantity = 1
        CurrentOrderType = "Delivery"
        CurrentPaymentMethod = "Cash on Delivery"
        CurrentCardType = "Visa"
        CurrentOrderNumber = String.Empty

        If txtCustomerName IsNot Nothing Then txtCustomerName.Text = String.Empty
        If txtPhone IsNot Nothing Then txtPhone.Text = String.Empty
        If txtDeliveryAddress IsNot Nothing Then txtDeliveryAddress.Text = String.Empty
        If dtpPickupDate IsNot Nothing Then dtpPickupDate.Value = Date.Today
        If cmbPickupTime IsNot Nothing AndAlso cmbPickupTime.Items.Count > 0 Then cmbPickupTime.SelectedIndex = 0
        If txtCardholder IsNot Nothing Then txtCardholder.Text = String.Empty
        If txtCardNumber IsNot Nothing Then txtCardNumber.Text = String.Empty
        If txtCvv IsNot Nothing Then txtCvv.Text = String.Empty
        If cmbExpiryMonth IsNot Nothing AndAlso cmbExpiryMonth.Items.Count > 0 Then cmbExpiryMonth.SelectedIndex = 0
        If cmbExpiryYear IsNot Nothing AndAlso cmbExpiryYear.Items.Count > 0 Then cmbExpiryYear.SelectedIndex = 0

        LoadSelectedProduct()
        SetOrderType("Delivery")
        SetPaymentMethod("Cash on Delivery")
        RefreshCartCount()
        RefreshCart()
    End Sub

    Private Function GetProductImage(product As Product) As Image
        Dim path As String = Theme.AssetPath("Resources", "Products", product.ImageFile)
        If Not System.IO.File.Exists(path) Then path = Theme.AssetPath("Resources", "Products", "ProductPlaceholder.jpg")
        Return GetCachedImage(path)
    End Function

    Private Function GetCachedImage(path As String) As Image
        If String.IsNullOrWhiteSpace(path) Then Return Nothing
        Dim cached As Image = Nothing
        If ImageCache.TryGetValue(path, cached) Then Return cached
        Dim loaded As Image = Theme.LoadImageCopy(path)
        If loaded IsNot Nothing Then ImageCache(path) = loaded
        Return loaded
    End Function

#End Region
End Class
