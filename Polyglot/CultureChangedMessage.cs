using System.Globalization;
using CommunityToolkit.Mvvm.Messaging.Messages;

namespace Polyglot;

public sealed class CultureChangedMessage(CultureInfo culture) : ValueChangedMessage<CultureInfo>(culture);
