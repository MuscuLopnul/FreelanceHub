const connection = new signalR.HubConnectionBuilder()
    .withUrl("/chatHub")
    .withAutomaticReconnect()
    .build();

const statusTexts = {
    None: "No active chat",
    Pending: "Request pending",
    Active: "Chat active",
    Declined: "Request declined",
    Ended: "Chat ended"
};

let currentChatId = null;

const widget = document.getElementById("chat-widget");
const panel = document.getElementById("chat-panel");
const messages = document.getElementById("chat-messages");
const errorBox = document.getElementById("chat-error");
const messageInput = document.getElementById("chat-message-input");

function openChat() {
    panel.hidden = false;
    widget.classList.add("open");
}

function closeChat() {
    panel.hidden = true;
    widget.classList.remove("open");
}

function updateStatus(status) {
    widget.dataset.status = status;

    document.getElementById("chat-status").textContent = statusTexts[status];

    errorBox.hidden = true;

    document.getElementById("chat-request").hidden = status !== "Pending" || !isClient;

    document.getElementById("chat-input-container").hidden = status !== "Active";

    document.getElementById("chat-end").hidden = status !== "Active";
}

function getErrorText(error) {
    const text = error && error.message ? error.message : "Something went wrong.";
    const marker = "HubException: ";
    const index = text.indexOf(marker);

    return index === -1 ? text : text.substring(index + marker.length);
}

function showError(error) {
    errorBox.textContent = getErrorText(error);
    errorBox.hidden = false;
    openChat();
}

function addMessage(senderId, content) {
    const message = document.createElement("div");

    message.className = senderId === currentUserId ? "chat-message mine" : "chat-message theirs";
    message.textContent = content;

    messages.appendChild(message);
    messages.scrollTop = messages.scrollHeight;
}

async function sendMessage() {
    const text = messageInput.value.trim();

    if (!text) {
        return;
    }

    try {
        await connection.invoke("SendMessage", currentChatId, text);
        messageInput.value = "";
    } catch (error) {
        showError(error);
    }
}

async function requestChat(clientId) {
    try {
        currentChatId = await connection.invoke("RequestChat", clientId);
        messages.replaceChildren();
        updateStatus("Pending");
        openChat();
    } catch (error) {
        showError(error);
    }
}

connection.on("ChatRequested", (chatId, freelancerId) => {
    currentChatId = chatId;
    messages.replaceChildren();
    updateStatus("Pending");
    openChat();
});

connection.on("ChatDeclined", () => {
    updateStatus("Declined");
    openChat();
});

connection.on("MessageReceived", (senderId, content) => {
    addMessage(senderId, content);
});

connection.on("ChatAccepted", async (chatId) => {
    currentChatId = chatId;

    try {
        await connection.invoke("StartChat", chatId);
        updateStatus("Active");
        openChat();
    } catch (error) {
        showError(error);
    }
});

connection.on("ChatEnded", () => {
    updateStatus("Ended");
});

document.getElementById("chat-toggle").onclick = openChat;

document.getElementById("chat-close").onclick = closeChat;

document.getElementById("chat-accept").onclick = async () => {
    try {
        await connection.invoke("AcceptChat", currentChatId);
    } catch (error) {
        showError(error);
    }
};

document.getElementById("chat-decline").onclick = async () => {
    try {
        await connection.invoke("DeclineChat", currentChatId);
    } catch (error) {
        showError(error);
    }
};

document.getElementById("chat-send").onclick = sendMessage;

messageInput.addEventListener("keydown", (event) => {
    if (event.key === "Enter") {
        sendMessage();
    }
});

document.getElementById("chat-end").onclick = async () => {
    try {
        await connection.invoke("StopChat", currentChatId);
    } catch (error) {
        showError(error);
    }
};

connection.start().catch((error) => console.error(error));