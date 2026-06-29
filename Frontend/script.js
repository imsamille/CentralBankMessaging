let intervaloSimulacao = null;
const bancos = ["BankA", "BankB", "BankC"];

function obterPorta(banco) {
    if (banco === "BankB") return 5002;
    if (banco === "BankC") return 5003;
    return 5001; // BankA padrão
}

async function enviarPixManual() {
    const senderBank = document.getElementById('senderBank').value;
    const payload = {
        receiverBank: document.getElementById('receiverBank').value,
        senderAccount: document.getElementById('senderAccount').value,
        receiverAccount: document.getElementById('receiverAccount').value,
        amount: parseFloat(document.getElementById('amount').value)
    };

    await executarPost(senderBank, payload);
}

async function executarPost(senderBank, payload) {
    const porta = obterPorta(senderBank);
    const url = `http://localhost:${porta}/api/transactions`;

    try {
        const response = await fetch(url, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        });

        if (response.ok) {
            const data = await response.json();
            adicionarAoLog(`[${senderBank}] ✔️ Sucesso: ${data.transactionId} | R$ ${payload.amount.toFixed(2)}`);
        } else {
            adicionarAoLog(`[${senderBank}] ❌ Erro na API`);
        }
    } catch (error) {
        adicionarAoLog(`[${senderBank}] 🔌 Erro de conexão (Porta ${porta})`);
    }
}

function alternarSimulacao() {
    const btn = document.getElementById('btnIniciar');
    
    if (intervaloSimulacao) {
        clearInterval(intervaloSimulacao);
        intervaloSimulacao = null;
        btn.textContent = "Iniciar Fluxo Contínuo";
        btn.classList.remove('ativo');
    } else {
        btn.textContent = "🛑 Parar Simulação";
        btn.classList.add('ativo');
        
        // Loop a cada 1.5 segundos simulando movimentação real do ecossistema PIX (Item 6.2)
        intervaloSimulacao = setInterval(() => {
            const origem = bancos[Math.floor(Math.random() * bancos.length)];
            let destino = bancos[Math.floor(Math.random() * bancos.length)];
            while (origem === destino) { destino = bancos[Math.floor(Math.random() * bancos.length)]; }

            const payload = {
                receiverBank: destino,
                senderAccount: Math.floor(10000 + Math.random() * 90000).toString(),
                receiverAccount: Math.floor(10000 + Math.random() * 90000).toString(),
                amount: parseFloat((Math.random() * 500 + 5).toFixed(2))
            };

            executarPost(origem, payload);
        }, 1500);
    }
}

function adicionarAoLog(texto) {
    const logList = document.getElementById('logList');
    const li = document.createElement('li');
    li.textContent = texto;
    logList.insertBefore(li, logList.firstChild);
}