const stockSymbol = document.getElementById("StockSymbol").value;

const connection = new signalR.HubConnectionBuilder()
    .withUrl("/stockHub")
    .withAutomaticReconnect()
    .build();
connection.on("ReceiveTrade", function (trade) {
    if (trade.symbol !== stockSymbol.toUpperCase()) return;

    $(".price").text(trade.price.toFixed(2)); 
    $("#price").val(trade.price.toFixed(2));  
});

connection.onreconnected(function () {
    connection.invoke("Subscribe", stockSymbol).catch(err => console.error(err));
});

async function start() {
    try {
        await connection.start();
        await connection.invoke("Subscribe", stockSymbol);
    } catch (err) {
        console.error("SignalR connection failed, retrying in 5s", err);
        setTimeout(start, 5000);
    }
}

start();
