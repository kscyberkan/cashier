class Packet {
    private buffer: Buffer;
    private readPos: number;

    constructor(packetId: number) {
        this.buffer = Buffer.alloc(0);
        this.readPos = 4; // ข้าม packet id ไป

        if (packetId !== undefined) {
            this.writeInt(packetId);
        }
    }

    public forceCopyBuffer(data: Buffer) {
        this.buffer = data;
        this.readPos = 4;
    }

    public getPacketID() : number {
        return this.buffer.readInt32LE(0);
    }

    private appendBuffer(data: Buffer) {
        this.buffer = Buffer.concat([this.buffer, data]);
    }

    public writeBytes(value: Buffer) {
        this.writeInt(value.length);
        this.appendBuffer(value);
    }

    public writeShort(value: number) {
        const buffer = Buffer.alloc(2);
        buffer.writeInt16LE(value);
        this.appendBuffer(buffer);
    }

    public writeInt(value: number) {
        const buffer = Buffer.alloc(4);
        buffer.writeInt32LE(value);
        this.appendBuffer(buffer);
    }

    public writeLong(value: bigint) {
        const buffer = Buffer.alloc(8);
        buffer.writeBigInt64LE(BigInt(value));
        this.appendBuffer(buffer);
    }

    public writeFloat(value: number) {
        const buffer = Buffer.alloc(4);
        buffer.writeFloatLE(value);
        this.appendBuffer(buffer);
    }

    public writeBool(value: boolean) {
        this.appendBuffer(Buffer.from([value ? 1 : 0]));
    }

    public writeString(value: string) {
        const stringBuffer = Buffer.from(value, 'utf8');
        this.writeInt(stringBuffer.length);
        this.appendBuffer(stringBuffer);
    }

    public readBytes(movePos: boolean = true): Buffer {
        let length: number = this.readInt(movePos);
        const value: Buffer = this.buffer.subarray(this.readPos, this.readPos + length);

        if (movePos) this.readPos += 4;

        return value;
    }

    public readShort(movePos: boolean = true): number {
        const value: number = this.buffer.readInt16LE(this.readPos);

        if (movePos) this.readPos += 2;

        return value;
    }

    public readInt(movePos: boolean = true): number {
        const value: number = this.buffer.readInt32LE(this.readPos);

        if (movePos) this.readPos += 4;

        return value;
    }

    public readLong(movePos: boolean = true): bigint {
        const value: bigint = this.buffer.readBigInt64LE(this.readPos);

        if (movePos) this.readPos += 8;

        return value;
    }

    public readFloat(movePos: boolean = true): number {
        const value: number = this.buffer.readFloatLE(this.readPos);

        if (movePos) this.readPos += 4;

        return value;
    }

    public readBool(movePos: boolean = true): boolean {
        const value: boolean = this.buffer.readUInt8(this.readPos) === 1;

        if (movePos) this.readPos += 1;

        return value;
    }

    public readString(movePos: boolean = true): string {
        const readPos = this.readPos + 4;
        const length = this.readInt(movePos);
        const value: string = this.buffer.toString('utf8', readPos, readPos + length);

        if (movePos) this.readPos += length;

        return value;
    }

    public toBuffer(): Buffer {
        return this.buffer;
    }
}

export default Packet;