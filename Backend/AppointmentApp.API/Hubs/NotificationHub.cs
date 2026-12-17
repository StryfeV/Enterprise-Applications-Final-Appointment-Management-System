using System.Collections.Concurrent;
using Microsoft.AspNetCore.SignalR;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Hubs;

public class NotificationHub : Hub
{
    private static readonly ConcurrentDictionary<string, string> ConnectionUsers = new();
    private static readonly ConcurrentDictionary<string, ConcurrentDictionary<string, byte>> UserConnections = new();

    public override async Task OnConnectedAsync()
    {
        var userId = Context.GetHttpContext()?.Request.Query["userId"].ToString();
        if (int.TryParse(userId, out _))
        {
            ConnectionUsers[Context.ConnectionId] = userId!;
            var connections = UserConnections.GetOrAdd(userId!, _ => new ConcurrentDictionary<string, byte>());
            connections[Context.ConnectionId] = 0;
            await Groups.AddToGroupAsync(Context.ConnectionId, UserGroup(userId!), Context.ConnectionAborted);
            await Clients.All.SendAsync("UserOnline", userId, Context.ConnectionAborted);
        }

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (ConnectionUsers.TryRemove(Context.ConnectionId, out var userId) &&
            UserConnections.TryGetValue(userId, out var connections))
        {
            connections.TryRemove(Context.ConnectionId, out _);
            if (connections.IsEmpty)
            {
                UserConnections.TryRemove(userId, out _);
                await Clients.All.SendAsync("UserOffline", userId);
            }
        }

        await base.OnDisconnectedAsync(exception);
    }

    public Task<IReadOnlyCollection<string>> GetOnlineUsers()
    {
        return Task.FromResult<IReadOnlyCollection<string>>(UserConnections.Keys.ToArray());
    }

    public static string UserGroup(string userId) => $"user:{userId}";
}
