import express from 'express';
import https from 'https';
import http from 'http';
import fs from 'fs';
import WebSocket, { WebSocketServer } from 'ws';
import api from "@network/api";
import cors from 'cors';
import Packet from '@network/packet';
import cc from '@/utils/command_color';
import hanlder from './handler';
import { disconnect } from '../main';

const httpsOptions = {
    key: fs.readFileSync('./src/network/cert/localhost-key.pem'),
    cert: fs.readFileSync('./src/network/cert/localhost.pem')
};

const app = express();
const serverHTTPS = https.createServer(httpsOptions, app);
const serverHTTP = http.createServer(app);
const wss = new WebSocketServer({ server: serverHTTPS });
const ws = new WebSocketServer({ server: serverHTTP });

app.use(cors());

app.disable('x-powered-by');
app.use(express.json({ limit: '50mb' }));
app.use(express.urlencoded({ limit: '50mb', extended: true }));
app.use("/api", api);


[ws, wss].forEach(websocketServer => {
    websocketServer.on('connection', (socket: WebSocket, req: http.IncomingMessage) => {
        //console.log(`Connected from client: ${req.socket.remoteAddress}`);

        socket.on('message', (data: Buffer) => {
            const packet = new Packet(0);
            packet.forceCopyBuffer(data);

            hanlder(socket, packet);
        });

        socket.on('close', () => {
            //console.log(`Disconnected from client: ${req.socket.remoteAddress}`);
            disconnect(socket);
        });
    });
});

serverHTTPS.listen(443, () => {
    console.log(`HTTPS / WSS => [${cc.Green("READY")}]`);
});

serverHTTP.listen(80, () => {
    console.log(`HTTP / WS => [${cc.Green("READY")}]`);
});

function onClose() {
    [ws, wss].forEach(websocketServer => {
        websocketServer.clients.forEach(socket => {
            socket.close();
        });
    });

    serverHTTPS.close(() => {
        serverHTTP.close(() => {
            console.log('Server closed');
            process.exit(0);
        });
    });
}

process.on('SIGTERM', onClose);
process.on('SIGINT', onClose);