using FreelanceHub.Data;
using FreelanceHub.Data.Models.Chat;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FreelanceHub.Chat
{
    [Authorize]
    public class ChatSessionHub : Hub
    {
        private readonly ApplicationDbContext _context;

        public ChatSessionHub(ApplicationDbContext context)
        {
            _context = context;
        }

        protected string UserId => Context.User!.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public async Task<int> RequestChat(string clientId)
        {
            if (UserId == clientId)
                throw new HubException("You cannot chat with yourself.");

            var clientExists = await _context.Users.AnyAsync(u => u.Id == clientId);

            if (!clientExists)
                throw new HubException("Client not found.");

            var existingChat = await _context
                .ChatSessions
                .FirstOrDefaultAsync(c => c.FreelancerId == UserId && c.ClientId == clientId);

            if (existingChat != null)
                throw new HubException("A chat already exists.");

            var chat = new ChatSession
            {
                FreelancerId = UserId,
                ClientId = clientId,
                Status = ChatStatus.Pending
            };

            _context.ChatSessions.Add(chat);
            await _context.SaveChangesAsync();

            await Clients.User(clientId).SendAsync(
                MessageTypes.RequestChatType,
                chat.Id,
                UserId
            );

            return chat.Id;
        }

        public async Task AcceptChat(int chatId)
        {
            var chat = await _context.ChatSessions
                .FirstOrDefaultAsync(c => c.Id == chatId);

            if (chat == null || chat.ClientId != UserId)
                throw new HubException("Chat not found.");

            if (chat.Status != ChatStatus.Pending)
                throw new HubException("This request is no longer pending.");

            chat.Status = ChatStatus.Active;

            await _context.SaveChangesAsync();

            await Clients.User(chat.FreelancerId).SendAsync(MessageTypes.AcceptChatType, chat.Id);
            await Clients.Caller.SendAsync(MessageTypes.AcceptChatType, chat.Id);
        }

        public async Task DeclineChat(int chatId)
        {
            var chat = await _context.ChatSessions
                .FirstOrDefaultAsync(c => c.Id == chatId);

            if (chat == null || chat.ClientId != UserId)
                throw new HubException("Chat not found.");

            if (chat.Status != ChatStatus.Pending)
                throw new HubException("This request is no longer pending.");

            chat.Status = ChatStatus.Declined;

            await _context.SaveChangesAsync();

            await Clients.User(chat.FreelancerId).SendAsync(MessageTypes.DeclineChatType, chat.Id);
            await Clients.Caller.SendAsync(MessageTypes.DeclineChatType, chat.Id);
        }
    }
}