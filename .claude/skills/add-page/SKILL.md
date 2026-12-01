---
name: add-page
description: Add a page (view + view model) to this Inventor add-in's WPF shell window, with a design-time stand-in so it also runs in the Executable project without Inventor. Use when the user asks for a new window page, screen, form, dialog content or UI for a feature.
---

# Add a page to the shell window

The add-in has one WPF window, `ShellWindow` in `MyAddin.UI`, that shows pages. The start page
is the reference: `Views/StartPage.xaml(.cs)`, `ViewModels/StartViewModel.cs`,
`Design/DesignActiveDocumentReader.cs`. Read those first. Below, `Thing` stands for the page.

`MyAddin.UI` never references Inventor. The page gets its data through interfaces from
`.Core`; in Inventor the real implementations come from `.Inventor`, in `Executable` the
stand-ins from `Design/`. If the interface doesn't exist yet, create it first (steps 1-3 of
the `add-command` skill).

## 1. View model

`src/MyAddin.UI/ViewModels/ThingViewModel.cs`:

```csharp
public partial class ThingViewModel : ViewModelBase, INavigationAware
{
    private readonly IThingService thingService;

    [ObservableProperty] private string name = "";

    public ThingViewModel(IThingService thingService) => this.thingService = thingService;

    public void OnNavigatedTo(object parameter) => Load();
    public void OnNavigatedFrom() { }

    [RelayCommand]
    private void Load() { /* read through thingService */ }
}
```

- CommunityToolkit.Mvvm: `[ObservableProperty]` on a private field, `[RelayCommand]` on a
  method; the class must be `partial`.
- `INavigationAware.OnNavigatedTo` is where the page loads its data, not the constructor.
- Status bar text: `WeakReferenceMessenger.Default.Send(new StatusTextUpdatedMessage("..."))`.

## 2. View

`src/MyAddin.UI/Views/ThingPage.xaml` + `.xaml.cs`: a `Page`, view model through the
constructor, the shared styles merged in.

```xml
<Page x:Class="MyAddin.UI.Views.ThingPage"
      xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
      xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
      xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
      xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
      xmlns:vm="clr-namespace:MyAddin.UI.ViewModels"
      d:DataContext="{d:DesignInstance vm:ThingViewModel, IsDesignTimeCreatable=False}"
      mc:Ignorable="d">
    <Page.Resources>
        <ResourceDictionary Source="pack://application:,,,/MyAddin.UI;component/Resources.xaml" />
    </Page.Resources>
    ...
</Page>
```

```csharp
public partial class ThingPage : Page
{
    public ThingPage(ThingViewModel viewModel)
    {
        DataContext = viewModel;
        InitializeComponent();
    }
}
```

Use the converters and styles from `Resources.xaml` (for example `TrueToVisibility`,
`FalseToVisibility`) before writing new ones.

## 3. Register

In `src/MyAddin.UI/ServicesHelper.cs`:

```csharp
services.AddTransient<ThingPage>();
services.AddTransient<ThingViewModel>();
...
pageService.Configure<ThingViewModel, ThingPage>();   // inside the IPageService factory
```

and the design-time stand-in, inside `if (isDesignMode)`:

```csharp
services.AddSingleton<IThingService, DesignThingService>();
```

`src/MyAddin.UI/Design/DesignThingService.cs` returns fixed, realistic sample data.

## 4. Open it

From a command (see `Samples/SampleUiCommand.cs`): open the shell and navigate to the page.

```csharp
viewModel.NavigateToPage(typeof(ThingViewModel).FullName!);
```

From another page: inject `INavigationService` and call
`NavigateTo(typeof(ThingViewModel).FullName)`.

## 5. Check

```
dotnet build MyAddin.sln -c Debug -p:InventorVersion=2026 -p:DevDeployBundle=false
```

To see the page without Inventor, temporarily navigate to it in `src/Executable/App.xaml.cs`
(`OnStartup`) and run the `Executable` project; it uses the design-time stand-ins. Ask the user
to look at it: you can build it, but only they can see whether it looks right.
