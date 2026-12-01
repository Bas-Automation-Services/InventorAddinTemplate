using CommunityToolkit.Mvvm.Messaging.Messages;

namespace MyAddin.UI.Messages;

public class StatusTextUpdatedMessage(string message) : ValueChangedMessage<string>(message);