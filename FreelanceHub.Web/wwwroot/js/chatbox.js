
const connection = new signalR.HubConnectionBuilder()
    .withUrl("/chatHub")
    .withAutomaticReconnect()
    .build();

let currentChatId = null;
let chatStatus = "None";

// Update status
function updateStatus(status) {
    chatStatus = status;

    document.getElementById("chat-status").textContent = status;

    document.getElementById("chat-request").hidden =
        status !== "Pending" || !isClient;

    document.getElementById("chat-input-container").hidden =
        status !== "Active";

    document.getElementById("chat-end").hidden =
        status !== "Active";
}

async function requestChat(clientId) {
    await connection.invoke("RequestChat", clientId);
}

// From server
connection.on("ChatRequested", (chatId, freelancerId) => {
    currentChatId = chatId;
    updateStatus("Pending");
});

connection.on("ChatDeclined", () => {
    updateStatus("Declined");
});

connection.on("MessageReceived", (senderId, content, sentAt) => {
    const message = document.createElement("p");

    message.textContent =
        (senderId === currentUserId ? "You: " : "Other: ") + content;

    document.getElementById("chat-messages").appendChild(message);
});

connection.on("ChatAccepted", async (chatId) => {
    currentChatId = chatId;

    await connection.invoke("StartChat", chatId);

    updateStatus("Active");
});

connection.on("ChatEnded", () => {
    updateStatus("Ended");
});

// From UI
document.getElementById("chat-accept").onclick = async () => {
    await connection.invoke("AcceptChat", currentChatId);
};

document.getElementById("chat-decline").onclick = async () => {
    await connection.invoke("DeclineChat", currentChatId);
};

document.getElementById("chat-send").onclick = async () => {
    const input = document.getElementById("chat-message-input");

    if (!input.value.trim())
        return;

    await connection.invoke(
        "SendMessage",
        currentChatId,
        input.value.trim()
    );

    input.value = "";
};

document.getElementById("chat-end").onclick = async () => {
    await connection.invoke("StopChat", currentChatId);
};

// Connect
connection.start().then();
