private void BuildHome()
{
    var layout = new Grid();

    layout.ColumnDefinitions.Add(
        new ColumnDefinition { Width = new GridLength(0.9, GridUnitType.Star) });

    layout.ColumnDefinitions.Add(
        new ColumnDefinition { Width = new GridLength(1.6, GridUnitType.Star) });

    // LEFT SIDE
    var left = new StackPanel
    {
        Margin = new Thickness(0, 5, 24, 0)
    };

    // TWI STRAP LOGO
    var logoGrid = new Grid
    {
        Width = 125,
        Height = 125,
        HorizontalAlignment = HorizontalAlignment.Left
    };

    var logoShape = new Border
    {
        Width = 88,
        Height = 88,
        Background = Brushes.White,
        CornerRadius = new CornerRadius(8),
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Center,
        RenderTransformOrigin = new Point(0.5, 0.5),
        RenderTransform = new RotateTransform(45)
    };

    var logoLetter = new TextBlock
    {
        Text = "T",
        FontSize = 58,
        FontWeight = FontWeights.Black,
        Foreground = Brush("#090909"),
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Center
    };

    logoShape.Child = logoLetter;
    logoGrid.Children.Add(logoShape);

    left.Children.Add(logoGrid);

    left.Children.Add(Text(
        "TWI_STRAP", 27, true, "#FFFFFF", 0, 18));

    left.Children.Add(Text(
        "Version 1.0", 12, false, "#888888", 0, 5));

    left.Children.Add(Text(
        "Your Roblox.\nYour launcher.", 21, true, "#FFFFFF", 0, 30));

    left.Children.Add(Text(
        "A simple way to manage your Roblox setup.",
        12, false, "#999999", 0, 10));

    left.Children.Add(Text(
        "ABOUT TWI_STRAP", 10, true, "#777777", 0, 35));

    left.Children.Add(ActionButton(
        "About TWI_STRAP",
        () => MessageBox.Show(
            "TWI_STRAP is an independent Roblox launcher project.",
            "About TWI_STRAP",
            MessageBoxButton.OK,
            MessageBoxImage.Information)));

    left.Children.Add(ActionButton(
        "Open Roblox Website",
        () => OpenUrl("https://www.roblox.com/")));

    left.Children.Add(Text(
        "HELP & COMMUNITY", 10, true, "#777777", 0, 22));

    left.Children.Add(ActionButton(
        "Join Discord",
        () => MessageBox.Show(
            "Add your official TWI_STRAP Discord invite here.",
            "TWI_STRAP",
            MessageBoxButton.OK,
            MessageBoxImage.Information)));

    Grid.SetColumn(left, 0);
    layout.Children.Add(left);

    // RIGHT SIDE
    var right = new StackPanel();

    // STATUS CARD
    var statusPanel = new StackPanel();

    statusPanel.Children.Add(Text(
        "●  SYSTEM STATUS", 13, true, "#FFFFFF"));

    statusPanel.Children.Add(Text(
        FindRobloxPlayer() == null
            ? "Roblox installation not detected"
            : "Roblox installation detected",
        12, false, "#AAAAAA", 0, 7));

    var statusCard = new Border
    {
        Background = Brush("#171717"),
        BorderBrush = Brush("#303030"),
        BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(12),
        Padding = new Thickness(18),
        Margin = new Thickness(0, 0, 0, 15),
        Child = statusPanel
    };

    right.Children.Add(statusCard);

    // LAUNCH CARD
    var launchPanel = new StackPanel();

    launchPanel.Children.Add(Text(
        "Launch Roblox", 25, true, "#FFFFFF"));

    launchPanel.Children.Add(Text(
        "Jump into your favourite experiences.",
        12, false, "#BBBBBB", 0, 6));

    var launchButton = new Button
    {
        Content = "▶   LAUNCH ROBLOX",
        Height = 48,
        Margin = new Thickness(0, 22, 0, 0),
        Background = Brushes.White,
        Foreground = Brush("#090909"),
        FontSize = 13,
        FontWeight = FontWeights.Bold,
        BorderThickness = new Thickness(0),
        Cursor = System.Windows.Input.Cursors.Hand
    };

    launchButton.Click += (_, _) => LaunchRoblox();

    launchPanel.Children.Add(launchButton);

    var launchCard = new Border
    {
        Background = Brush("#202020"),
        BorderBrush = Brush("#383838"),
        BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(14),
        Padding = new Thickness(23),
        Margin = new Thickness(0, 0, 0, 15),
        Child = launchPanel
    };

    right.Children.Add(launchCard);

    // SETTINGS AND STUDIO CARDS
    var cards = new Grid();

    cards.ColumnDefinitions.Add(new ColumnDefinition());
    cards.ColumnDefinitions.Add(new ColumnDefinition());

    var settingsCard = CreateHomeCard(
        "⚙  Settings",
        "Configure TWI_STRAP",
        () => ShowPage("Settings"));

    var studioCard = CreateHomeCard(
        "▣  Studio",
        "Open Roblox Studio",
        LaunchStudio);

    settingsCard.Margin = new Thickness(0, 0, 7, 0);
    studioCard.Margin = new Thickness(7, 0, 0, 0);

    Grid.SetColumn(studioCard, 1);

    cards.Children.Add(settingsCard);
    cards.Children.Add(studioCard);

    right.Children.Add(cards);

    right.Children.Add(Text(
        "TWI_STRAP  •  Independent Roblox launcher",
        11, false, "#777777", 0, 22));

    Grid.SetColumn(right, 1);
    layout.Children.Add(right);

    ContentHost.Children.Add(layout);
}

private Border CreateHomeCard(
    string title,
    string description,
    Action action)
{
    var panel = new StackPanel();

    panel.Children.Add(Text(
        title, 15, true, "#FFFFFF"));

    panel.Children.Add(Text(
        description, 11, false, "#999999", 0, 7));

    var card = new Border
    {
        Background = Brush("#171717"),
        BorderBrush = Brush("#303030"),
        BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(12),
        Padding = new Thickness(17),
        Cursor = System.Windows.Input.Cursors.Hand,
        Child = panel
    };

    card.MouseLeftButtonUp += (_, _) => action();

    return card;
}
