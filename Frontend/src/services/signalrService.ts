import * as signalR from '@microsoft/signalr';
import { getAccessToken } from './api';
import { Message } from '../types';



const HUB_URL = import.meta.env.VITE_HUB_URL || '/hubs/chat';


class SignalRService {
  private connection: signalR.HubConnection | null = null;
  private reconnectAttempts = 0;


  async connect(): Promise<void> {
    if (this.connection?.state === signalR.HubConnectionState.Connected) return;


const token = getAccessToken();

this.connection = new signalR.HubConnectionBuilder()
  .withUrl(HUB_URL, {
    accessTokenFactory: () => token || '',
    skipNegotiation: false,
    transport: signalR.HttpTransportType.WebSockets | signalR.HttpTransportType.ServerSentEvents,
  })
  .withAutomaticReconnect([0, 2000, 5000, 10000, 30000])
  .configureLogging(signalR.LogLevel.Information)
  .build();
  

this.connection.onreconnected(() => {
  this.reconnectAttempts = 0;
  console.log('SignalR reconnected');
});

this.connection.onclose((error) => {
  console.error('SignalR connection closed:', error);
});

await this.connection.start();
console.log('SignalR connected');

  }


  async disconnect(): Promise<void> {
    if (this.connection) {
      await this.connection.stop();
      this.connection = null;
    }
  }


  // Event handlers
  onReceiveMessage(callback: (message: Message) => void): void {
    this.connection?.on('ReceiveMessage', callback);
  }


  onUserOnline(callback: (userId: string) => void): void {
    this.connection?.on('UserOnline', callback);
  }


  onUserOffline(callback: (userId: string) => void): void {
    this.connection?.on('UserOffline', callback);
  }


  onTyping(callback: (userId: string, chatId: string) => void): void {
    this.connection?.on('Typing', callback);
  }


  onStopTyping(callback: (userId: string, chatId: string) => void): void {
    this.connection?.on('StopTyping', callback);
  }


  onUnreadCountUpdated(callback: (chatId: string, count: number) => void): void {
    this.connection?.on('UnreadCountUpdated', callback);
  }


  onMessagesRead(callback: (data: { messageId: string; userId: string; chatId: string }) => void): void {
    this.connection?.on('MessagesRead', callback);
  }


  // Remove event handlers
  offReceiveMessage(): void {
    this.connection?.off('ReceiveMessage');
  }


  offUserOnline(): void {
    this.connection?.off('UserOnline');
  }


  offUserOffline(): void {
    this.connection?.off('UserOffline');
  }


  offTyping(): void {
    this.connection?.off('Typing');
  }


  offStopTyping(): void {
    this.connection?.off('StopTyping');
  }


  offUnreadCountUpdated(): void {
    this.connection?.off('UnreadCountUpdated');
  }


  offMessagesRead(): void {
    this.connection?.off('MessagesRead');
  }


  // Hub methods
  async sendMessage(chatId: string, content: string, type: string = 'Text', replyToId?: string): Promise<void> {
    await this.ensureConnection();
    await this.connection!.invoke('SendMessage', {
      chatId,
      content,
      type,
      replyToId,
    });
  }


  async markAsRead(messageId: string, chatId: string): Promise<void> {
    await this.ensureConnection();
    await this.connection!.invoke('MarkAsRead', messageId, chatId);
  }


  async sendTyping(chatId: string): Promise<void> {
    await this.ensureConnection();
    await this.connection!.invoke('Typing', chatId);
  }


  async stopTyping(chatId: string): Promise<void> {
    await this.ensureConnection();
    await this.connection!.invoke('StopTyping', chatId);
  }


  async joinChat(chatId: string): Promise<void> {
    await this.ensureConnection();
    await this.connection!.invoke('JoinChat', chatId);
  }


  async leaveChat(chatId: string): Promise<void> {
    await this.ensureConnection();
    await this.connection!.invoke('LeaveChat', chatId);
  }


  private async ensureConnection(): Promise<void> {
    if (!this.connection || this.connection.state !== signalR.HubConnectionState.Connected) {
      await this.connect();
    }
  }


  get isConnected(): boolean {
    return this.connection?.state === signalR.HubConnectionState.Connected;
  }
}


// Singleton instance
export const signalrService = new SignalRService();

