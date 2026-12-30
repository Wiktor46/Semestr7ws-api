using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Semestr7ws.Api.Hubs;

[Authorize(Roles = "Admin")]
public class NotificationsHub : Hub
{
}
