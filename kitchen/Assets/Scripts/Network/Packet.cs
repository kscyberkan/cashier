using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

internal class Packet
{
    private List<byte> buffer = new List<byte>();
    private byte[] readableBuffer = new byte[0];
    private int readPos = 4;

    internal Packet(byte[] _data)
    {
        buffer = _data.ToList();
        readableBuffer = _data;
        readPos = 4;
    }
    internal Packet(int packet_id)
    {
        buffer = new List<byte>();
        readableBuffer = new byte[0];
        readPos = 4;

        WriteInt(packet_id);
    }

    #region Functions
    internal int GetPacketID()
    {
        if (buffer.Count >= 4)
        {
            return BitConverter.ToInt32(readableBuffer, 0);
        }
        else
        {
            throw new Exception("invalid packet!!");
        }
    }
    internal byte[] ToArray()
    {
        readableBuffer = buffer.ToArray();
        return readableBuffer;
    }
    internal int Length()
    {
        return buffer.Count;
    }
    internal int UnreadLength()
    {
        return Length() - readPos;
    }
    internal void Reset(bool _shouldReset = true)
    {
        if (_shouldReset)
        {
            buffer.Clear();
            readableBuffer = new byte[0];
            readPos = 0;
        }
        else
        {
            readPos -= 4;
        }
    }
    #endregion

    #region Write Data
    internal void WriteByte(byte _value)
    {
        buffer.Add(_value);
    }
    internal void WriteBytes(byte[] _value)
    {
        WriteInt(_value.Length);
        buffer.AddRange(_value);
    }
    internal void WriteShort(short _value)
    {
        buffer.AddRange(BitConverter.GetBytes(_value));
    }
    internal void WriteInt(int _value)
    {
        buffer.AddRange(BitConverter.GetBytes(_value));
    }
    internal void WriteLong(long _value)
    {
        buffer.AddRange(BitConverter.GetBytes(_value));
    }
    internal void WriteFloat(float _value)
    {
        buffer.AddRange(BitConverter.GetBytes(_value));
    }
    internal void WriteBool(bool _value)
    {
        buffer.AddRange(BitConverter.GetBytes(_value));
    }
    internal void WriteString(string _value)
    {
        byte[] data = Encoding.UTF8.GetBytes(_value);
        WriteInt(data.Length);
        buffer.AddRange(data);
    }
    #endregion

    #region Read Data
    internal byte ReadByte(bool _moveReadPos = true)
    {
        if (buffer.Count > readPos)
        {
            byte _value = readableBuffer[readPos];
            if (_moveReadPos)
            {
                readPos += 1;
            }
            return _value;
        }
        else
        {
            throw new Exception("Could not read value of type 'byte'!");
        }
    }
    internal byte[] ReadBytes(bool _moveReadPos = true)
    {
        if (buffer.Count > readPos)
        {
            int _length = ReadInt();
            byte[] _value = buffer.GetRange(readPos, _length).ToArray();
            if (_moveReadPos)
            {
                readPos += _length;
            }
            return _value;
        }
        else
        {
            throw new Exception("Could not read value of type 'byte[]'!");
        }
    }
    internal short ReadShort(bool _moveReadPos = true)
    {
        if (buffer.Count > readPos)
        {
            short _value = BitConverter.ToInt16(readableBuffer, readPos);
            if (_moveReadPos)
            {
                readPos += 2;
            }
            return _value;
        }
        else
        {
            throw new Exception("Could not read value of type 'short'!");
        }
    }
    internal int ReadInt(bool _moveReadPos = true)
    {
        if (buffer.Count > readPos)
        {
            int _value = BitConverter.ToInt32(readableBuffer, readPos);
            if (_moveReadPos)
            {
                readPos += 4;
            }
            return _value;
        }
        else
        {
            throw new Exception("Could not read value of type 'int'!");
        }
    }
    internal long ReadLong(bool _moveReadPos = true)
    {
        if (buffer.Count > readPos)
        {
            long _value = BitConverter.ToInt64(readableBuffer, readPos);
            if (_moveReadPos)
            {
                readPos += 8;
            }
            return _value;
        }
        else
        {
            throw new Exception("Could not read value of type 'long'!");
        }
    }
    internal float ReadFloat(bool _moveReadPos = true)
    {
        if (buffer.Count > readPos)
        {
            float _value = BitConverter.ToSingle(readableBuffer, readPos);
            if (_moveReadPos)
            {
                readPos += 4;
            }
            return _value;
        }
        else
        {
            throw new Exception("Could not read value of type 'float'!");
        }
    }
    internal bool ReadBool(bool _moveReadPos = true)
    {
        if (buffer.Count > readPos)
        {
            bool _value = BitConverter.ToBoolean(readableBuffer, readPos);
            if (_moveReadPos)
            {
                readPos += 1;
            }
            return _value;
        }
        else
        {
            throw new Exception("Could not read value of type 'bool'!");
        }
    }
    internal string ReadString(bool _moveReadPos = true)
    {
        try
        {
            int _length = ReadInt();
            string _value = Encoding.UTF8.GetString(readableBuffer, readPos, _length);
            if (_moveReadPos && _value.Length > 0)
            {
                readPos += _length;
            }
            return _value;
        }
        catch
        {
            throw new Exception("Could not read value of type 'string'!");
        }
    }
    #endregion
}
