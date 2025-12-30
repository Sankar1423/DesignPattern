using Builder;

UIManager manager = new UIManager();

IUserProfileBuilder adminBuilder = new AdminProfileBuilder();
manager.Build(adminBuilder);
UserProfileUI adminUI = adminBuilder.GetUI();
adminUI.Show();

IUserProfileBuilder guestBuilder = new GuestProfileBuilder();
manager.Build(guestBuilder);
UserProfileUI guestUI = guestBuilder.GetUI();
guestUI.Show();

Console.ReadKey();