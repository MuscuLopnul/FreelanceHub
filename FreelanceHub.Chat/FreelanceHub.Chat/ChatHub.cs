using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using FreelanceHub.Data;
using FreelanceHub.Data.Models.Chat;

namespace FreelanceHub.Chat
{
    [Authorize]
    public class ChatHub : ChatSessionHub
    {
        private readonly ApplicationDbContext _context;

        public ChatHub(ApplicationDbContext context)
               : base(context)
        {
            _context = context;
        }

        private static string GetGroupName(int chatId)
            => $"chat_{chatId}";

        public async Task StartChat(int chatId)
        {
            var chat = await _context.ChatSessions.FirstOrDefaultAsync(c => c.Id == chatId);
            if (chat == null)
                throw new HubException("Chat not found.");

            if (chat.Status != ChatStatus.Active)
                throw new HubException("Chat is not active.");

            if (chat.FreelancerId != UserId && chat.ClientId != UserId)
                throw new HubException("Access denied.");

            await Groups.AddToGroupAsync(Context.ConnectionId, GetGroupName(chatId));
        }

        public async Task StopChat(int chatId)
        {
            var chat = await _context.ChatSessions.FirstOrDefaultAsync(c => c.Id == chatId);
            if (chat == null)
                throw new HubException("Chat not found.");

            if (chat.FreelancerId != UserId && chat.ClientId != UserId)
                throw new HubException("Access denied.");

            if (chat.Status != ChatStatus.Active)
                throw new HubException("Chat is not active.");

            chat.Status = ChatStatus.Ended;
            await _context.SaveChangesAsync();

            await Clients.Group(GetGroupName(chatId)).SendAsync(MessageTypes.EndChatType);
        }

        public async Task SendMessage(int chatId, string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                throw new HubException("Message cannot be empty.");

            if (content.Length > 2000)
                throw new HubException("Message is too long.");

            var chat = await _context.ChatSessions.FirstOrDefaultAsync(c => c.Id == chatId);

            if (chat == null ||
                chat.Status != ChatStatus.Active)
                throw new HubException("Chat is not active.");

            if (chat.FreelancerId != UserId && chat.ClientId != UserId)
                throw new HubException("Access denied.");

            await Clients.Group(GetGroupName(chatId))
                .SendAsync(
                    MessageTypes.ReceiveMessageType,
                    UserId,
                    content);
        }
    }
}