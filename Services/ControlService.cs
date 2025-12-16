
using System.Runtime.InteropServices;
using System.Text;


namespace FanucFocas18iAPI.Services
{
    public class ControlService(ConnectionService connection)
    {
        // private readonly int sleepTime = 10;
        private readonly ConnectionService _connection = connection;

        //public int[] GetAbsPositions()
        //{
        //    lock (ConnectionService.@lock)
        //    {
        //        Focas1.ODBAXIS data = new()
        //        {
        //            data = new int[Focas1.MAX_AXIS]
        //        };

        //        short _ret = Focas1.cnc_absolute(
        //            _connection.Handle,
        //            -1,
        //            (short)Marshal.SizeOf(typeof(Focas1.ODBAXIS)),
        //            data
        //        );

        //        if (_ret != Focas1.EW_OK)
        //        {
        //            Console.WriteLine($"Error {_ret}. Couldn't read absolute positions. Thread Id: {Environment.CurrentManagedThreadId}. Retrying...");
        //            // Thread.Sleep(sleepTime);
        //            _connection.Disconnect();
        //            _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

        //            _ret = Focas1.cnc_absolute(
        //            _connection.Handle,
        //            -1,
        //            (short)Marshal.SizeOf(typeof(Focas1.ODBAXIS)),
        //            data
        //            );
        //        }

        //        if (_ret != Focas1.EW_OK)
        //            throw new Exception($"Error {_ret}. Couldn't read absolute positions. Thread Id: {Environment.CurrentManagedThreadId}.");

        //        Console.WriteLine($"Sending absolute positions {data.data}. Thread Id: {Thread.CurrentThread.ManagedThreadId}");
        //        return data.data;
        //    }
        //}

        public int[] GetAbsPositions()
        {
            lock (ConnectionService.@lock)
            {
                _connection.Disconnect();
                _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);
                //_connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);
                Focas1.ODBAXIS data = new()
                {
                    data = new int[Focas1.MAX_AXIS]
                };



                short _ret = Focas1.cnc_absolute(
                    _connection.Handle,
                    -1,
                    (short)Marshal.SizeOf(typeof(Focas1.ODBAXIS)),
                    data
                );

                

                if (_ret != Focas1.EW_OK)
                    throw new Exception($"Error {_ret}. Couldn't read absolute positions. Thread Id: {Environment.CurrentManagedThreadId}.");

                Console.WriteLine($"Sending absolute positions {data.data}. Thread Id: {Thread.CurrentThread.ManagedThreadId}");
                //_connection.Disconnect();
                return data.data;
            }
        }

        public int GetAbsPosition(int axis)
        {
            lock (ConnectionService.@lock)
            {

                Focas1.ODBAXIS data = new()
                {
                    data = new int[Focas1.MAX_AXIS]
                };

                short _ret = Focas1.cnc_absolute(
                    _connection.Handle,
                    (short)axis,
                    (short)Marshal.SizeOf(typeof(Focas1.ODBAXIS)),
                    data
                );

                if (_ret != Focas1.EW_OK)
                {
                    Console.WriteLine($"Error {_ret}. Couldn't read absolute position of axis {axis}. Thread Id: {Environment.CurrentManagedThreadId}. Retrying...");
                    // Thread.Sleep(sleepTime);
                    _connection.Disconnect();
                    _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

                    _ret = Focas1.cnc_absolute(
                    _connection.Handle,
                    (short)axis,
                    (short)Marshal.SizeOf(typeof(Focas1.ODBAXIS)),
                    data
                    );
                }

                if (_ret != Focas1.EW_OK)
                    throw new Exception($"Error {_ret}. Couldn't read absolute position of axis {axis}. Thread Id: {Environment.CurrentManagedThreadId}.");

                Console.WriteLine($"Sending absolute position {data.data[0]}. Thread Id: {Thread.CurrentThread.ManagedThreadId}");
                return data.data[0];
            }
        }

        public int[] GetMachPositions()
        {
            lock (ConnectionService.@lock)
            {
                _connection.Disconnect();
                _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);
                //_connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

                Focas1.ODBAXIS data = new()
                {
                    data = new int[Focas1.MAX_AXIS]
                };

                short _ret = Focas1.cnc_machine(
                    _connection.Handle,
                    -1,
                    (short)Marshal.SizeOf(typeof(Focas1.ODBAXIS)),
                    data
                );

                
                    
                

                if (_ret != Focas1.EW_OK)
                    throw new Exception($"Error {_ret}. Couldn't read machine positions. Thread Id: {Environment.CurrentManagedThreadId}.");

                Console.WriteLine($"Sending machine positions {data.data}. Thread Id: {Thread.CurrentThread.ManagedThreadId}");
                //_connection.Disconnect();

                return data.data;
            }
        }

        public int GetMachPosition(int axis)
        {
            lock (ConnectionService.@lock)
            {
                Focas1.ODBAXIS data = new()
                {
                    data = new int[Focas1.MAX_AXIS]
                };

                short _ret = Focas1.cnc_machine(
                    _connection.Handle,
                    (short)axis,
                    (short)Marshal.SizeOf(typeof(Focas1.ODBAXIS)),
                    data
                );

                if (_ret != Focas1.EW_OK)
                {
                    Console.WriteLine($"Error {_ret}. Couldn't read machine position of axis {axis}. Thread Id: {Environment.CurrentManagedThreadId}. Retrying...");
                    // Thread.Sleep(sleepTime);
                    _connection.Disconnect();
                    _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

                    _ret = Focas1.cnc_machine(
                    _connection.Handle,
                    (short)axis,
                    (short)Marshal.SizeOf(typeof(Focas1.ODBAXIS)),
                    data
                    );
                }

                if (_ret != Focas1.EW_OK)
                    throw new Exception($"Error {_ret}. Couldn't read machine position of axis {axis}. Thread Id: {Environment.CurrentManagedThreadId}.");

                Console.WriteLine($"Sending machine position {data.data[0]}. Thread Id: {Thread.CurrentThread.ManagedThreadId}");
                return data.data[0];
            }
        }

        public void StartJog(short axis, sbyte direction)
        {
            lock (ConnectionService.@lock)
            {
                _connection.Disconnect();
                _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);


                Console.WriteLine($"Llega el eje **{axis}**");
                short _ret;

                byte[] values = [0, 0];

                //if (_connection.Handle == 0)
                //    try
                //    {
                //        _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);
                //    }
                //    catch (Exception)
                //    {
                //        throw new Exception("Couldn't establish connection.");
                //    }

                if (direction == 1)
                {
                    values = [1, 0];
                }
                else if (direction == -1)
                {
                    values = [0, 1];
                }

                short startAddress = axis switch
                {
                    1 => 4000,
                    2 => 4002,
                    3 => 4004,
                    4 => 4006,
                    5 => 4008,
                    6 => 4010,
                    7 => 4012,
                    8 => 4014,
                    _ => throw new Exception("Invalid axis.")
                };

                Console.WriteLine($"La dirección de inicio es {startAddress} para el eje {axis}");

                Focas1.IODBPMC0 buf = new()
                {
                    type_a = 5,
                    type_d = 0,
                    datano_s = startAddress,
                    datano_e = (short)(startAddress + 1),
                    cdata = new byte[1024],
                };

                Array.Copy(values, buf.cdata, values.Length);
                ushort length = (ushort)(8 + values.Length);

                _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);

                //if (_ret != Focas1.EW_OK)
                //{
                    
                    
                //    _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);

                //    if (_ret == Focas1.EW_OK)
                //    {
                //        Console.WriteLine($"Starting jog.");

                //    }
                //}
                

            }
        }


        public void StartJogFeedrate(short axis, sbyte direction, int feedrate)
        {
            lock (ConnectionService.@lock)
            {
                //* Declare variables

                Focas1.IODBPMC0 buf;
                ushort length;
                short _ret;

                //* Write on jog axis and direction addresses

                byte[] jogVal = direction == 1 ? [(byte)(1 << (axis - 1)), 0] : [0, (byte)(1 << (axis - 1))];



                buf = new()
                {
                    type_a = 5,
                    type_d = 0,
                    datano_s = 4000,
                    datano_e = 4001,
                    cdata = new byte[1024],
                };

                Array.Copy(jogVal, buf.cdata, jogVal.Length);
                length = (ushort)(8 + jogVal.Length);

                _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);

                if (_ret != Focas1.EW_OK)
                {
                    Console.WriteLine($"Error {_ret}. Couldn't write on addresses 4000 and 4001 to start jog. Thread Id: {Environment.CurrentManagedThreadId}. Retrying...");
                    // Thread.Sleep(sleepTime);
                    _connection.Disconnect();
                    _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

                    _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);
                    if (_ret == Focas1.EW_OK)
                    {
                        Console.WriteLine($"Values {string.Join(", ", jogVal)} written successfully on addresses 4000 and 4001 to start jog. Thread Id: {Environment.CurrentManagedThreadId}.");
                    }
                }

                //* Write on address 4050 to enable feedrate jog

                buf = new()
                {
                    type_a = 5,
                    type_d = 0,
                    datano_s = 4050,
                    datano_e = 4050,
                    cdata = new byte[1024],
                };

                Array.Copy((byte[])[1], buf.cdata, 1);

                _ret = Focas1.pmc_wrpmcrng(_connection.Handle, 9, buf);

                if (_ret != Focas1.EW_OK)
                {
                    Console.WriteLine($"Error {_ret}. Couldn't write on address 4050. Thread Id: {Environment.CurrentManagedThreadId}. Retrying...");
                    // Thread.Sleep(sleepTime);
                    _connection.Disconnect();
                    _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

                    _ret = Focas1.pmc_wrpmcrng(_connection.Handle, 9, buf);
                    if (_ret == Focas1.EW_OK)
                    {
                        Console.WriteLine($"Value {(byte[])[1]} written successfully on address 4050. Thread Id: {Environment.CurrentManagedThreadId}.");
                    }
                }

                //* Write on address 4100 to set feedrate value

                byte[] feedrateVal = [(byte)feedrate];

                buf = new()
                {
                    type_a = 5,
                    type_d = 0,
                    datano_s = 4100,
                    datano_e = 4100,
                    cdata = new byte[1024],
                };

                Array.Copy(feedrateVal, buf.cdata, feedrateVal.Length);
                length = (ushort)(8 + feedrateVal.Length);

                _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);

                if (_ret != Focas1.EW_OK)
                {
                    Console.WriteLine($"Error {_ret}. Couldn't write on address 4100. Thread Id: {Environment.CurrentManagedThreadId}. Retrying...");
                    // Thread.Sleep(sleepTime);
                    _connection.Disconnect();
                    _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

                    _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);
                    if (_ret == Focas1.EW_OK)
                    {
                        Console.WriteLine($"Value {feedrateVal} written successfully on address 4100. Thread Id: {Environment.CurrentManagedThreadId}.");
                    }
                }
            }
        }

        // public void StartJogFeedrateTwoAxis(short[] axes, sbyte[] directions, int feedrate)
        // {
        //     lock (ConnectionService.@lock)
        //     {
        //         //* Declare variables

        //         Focas1.IODBPMC0 buf;
        //         ushort length;
        //         short _ret;

        //         //* Write on jog axis and direction addresses

        //         byte[] values = [0, 0];

        //         byte[] jogVal = direction == 1 ? [(byte)(1 << (axes[0] - 1)), 0] : [0, (byte)(1 << (axes[0] - 1))];


        //         buf = new()
        //         {
        //             type_a = 5,
        //             type_d = 0,
        //             datano_s = 4000,
        //             datano_e = 4001,
        //             cdata = new byte[1024],
        //         };

        //         Array.Copy(jogVal, buf.cdata, jogVal.Length);
        //         length = (ushort)(8 + jogVal.Length);

        //         _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);

        //         if (_ret != Focas1.EW_OK)
        //         {
        //             Console.WriteLine($"Error {_ret}. Couldn't write on addresses 4000 and 4001 to start jog. Thread Id: {Environment.CurrentManagedThreadId}. Retrying...");
        //             // Thread.Sleep(sleepTime);
        //             _connection.Disconnect();
        //             _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

        //             _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);
        //             if (_ret == Focas1.EW_OK)
        //             {
        //                 Console.WriteLine($"Values {string.Join(", ", jogVal)} written successfully on addresses 4000 and 4001 to start jog. Thread Id: {Environment.CurrentManagedThreadId}.");
        //             }
        //         }

        //         //* Write on address 4050 to enable feedrate jog

        //         buf = new()
        //         {
        //             type_a = 5,
        //             type_d = 0,
        //             datano_s = 4050,
        //             datano_e = 4050,
        //             cdata = new byte[1024],
        //         };

        //         Array.Copy((byte[])[1], buf.cdata, 1);

        //         _ret = Focas1.pmc_wrpmcrng(_connection.Handle, 9, buf);

        //         if (_ret != Focas1.EW_OK)
        //         {
        //             Console.WriteLine($"Error {_ret}. Couldn't write on address 4050. Thread Id: {Environment.CurrentManagedThreadId}. Retrying...");
        //             // Thread.Sleep(sleepTime);
        //             _connection.Disconnect();
        //             _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

        //             _ret = Focas1.pmc_wrpmcrng(_connection.Handle, 9, buf);
        //             if (_ret == Focas1.EW_OK)
        //             {
        //                 Console.WriteLine($"Value {(byte[])[1]} written successfully on address 4050. Thread Id: {Environment.CurrentManagedThreadId}.");
        //             }
        //         }

        //         //* Write on address 4100 to set feedrate value

        //         byte[] feedrateVal = [(byte)feedrate];

        //         buf = new()
        //         {
        //             type_a = 5,
        //             type_d = 0,
        //             datano_s = 4100,
        //             datano_e = 4100,
        //             cdata = new byte[1024],
        //         };

        //         Array.Copy(feedrateVal, buf.cdata, feedrateVal.Length);
        //         length = (ushort)(8 + feedrateVal.Length);

        //         _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);

        //         if (_ret != Focas1.EW_OK)
        //         {
        //             Console.WriteLine($"Error {_ret}. Couldn't write on address 4100. Thread Id: {Environment.CurrentManagedThreadId}. Retrying...");
        //             // Thread.Sleep(sleepTime);
        //             _connection.Disconnect();
        //             _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

        //             _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);
        //             if (_ret == Focas1.EW_OK)
        //             {
        //                 Console.WriteLine($"Value {feedrateVal} written successfully on address 4100. Thread Id: {Environment.CurrentManagedThreadId}.");
        //             }
        //         }
        //     }
        // }

        public void StopJog(short[] axes)
        {

            lock (ConnectionService.@lock)
            {
                _connection.Disconnect();
                _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);


                short firstAddress = axes[0] switch
                {
                    1 => 4000,
                    2 => 4002,
                    3 => 4004,
                    4 => 4006,
                    5 => 4008,
                    6 => 4010,
                    7 => 4012,
                    8 => 4014,
                    _ => throw new Exception("Invalid axis.")
                };

                short secondAddress = axes[1] switch
                {
                    1 => 4000,
                    2 => 4002,
                    3 => 4004,
                    4 => 4006,
                    5 => 4008,
                    6 => 4010,
                    7 => 4012,
                    8 => 4014,
                    _ => throw new Exception("Invalid axis.")
                };

                Console.WriteLine("Iniciando funcion de STOPJOG");
                Focas1.IODBPMC0 buf = new()
                {
                    type_a = 5,
                    type_d = 0,
                    datano_s = firstAddress,
                    datano_e = (short)(firstAddress + 1),
                    cdata = new byte[8],
                };

                byte[] values = [0, 0];

                Array.Copy(values, buf.cdata, values.Length);
                ushort length = (ushort)(8 + values.Length);

                short _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);
                Console.WriteLine(_ret);

                //if (_ret != Focas1.EW_OK)
                //{
                //Console.WriteLine($"Error {_ret}. Couldn't write on addresses 4000 and 4001 to stop jog. Thread Id: {Environment.CurrentManagedThreadId}. Retrying...");
                // Thread.Sleep(sleepTime);
                //_connection.Disconnect();
                //_connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

                //_ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);
                if (_ret == Focas1.EW_OK)
                {
                    Console.WriteLine($"Value {(byte[])[0, 0]} written successfully on address 4000 and 4001 to stop jog. Thread Id: {Environment.CurrentManagedThreadId}.");
                }
                //}

                _connection.Disconnect();
                _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

                buf = new()
                {
                    type_a = 5,
                    type_d = 0,
                    datano_s = secondAddress,
                    datano_e = (short)(secondAddress + 1),
                    cdata = new byte[8],
                };



                Array.Copy(values, buf.cdata, values.Length);


                _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);
                Console.WriteLine(_ret);

                //if (_ret != Focas1.EW_OK)
                //{
                //    Console.WriteLine($"Error {_ret}. Couldn't write on addresses 4000 and 4001 to stop jog. Thread Id: {Environment.CurrentManagedThreadId}. Retrying...");
                //    // Thread.Sleep(sleepTime);
                //    _connection.Disconnect();
                //    _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

                //    _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);
                if (_ret == Focas1.EW_OK)
                {
                    Console.WriteLine($"Value {(byte[])[0, 0]} written successfully on address 4000 and 4001 to stop jog. Thread Id: {Environment.CurrentManagedThreadId}.");
                }
                //}
            }
        }

        //public int GetMode()
        //{
        //    lock (ConnectionService.@lock)
        //    {
        //        Focas1.ODBST data = new();

        //        short _ret = Focas1.cnc_statinfo(_connection.Handle, data);

        //        if (_ret != Focas1.EW_OK)
        //        {
        //            Console.WriteLine($"Error {_ret}. Couldn't read mode. Thread Id: {Environment.CurrentManagedThreadId}. Retrying...");
        //            // Thread.Sleep(sleepTime);
        //            _connection.Disconnect();
        //            _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

        //            _ret = Focas1.cnc_statinfo(_connection.Handle, data);
        //        }

        //        if (_ret != Focas1.EW_OK)
        //            throw new Exception($"Error {_ret}. Couldn't read mode. Thread Id: {Environment.CurrentManagedThreadId}.");

        //        Console.WriteLine($"Sending mode {data.aut}. Thread Id: {Environment.CurrentManagedThreadId}");
        //        return data.aut;
        //    }
        //}

        public short[] GetInfoStatus()
        {
            lock (ConnectionService.@lock)
            {
                _connection.Disconnect();
                _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);
                //_connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

                Focas1.ODBST data = new();

                short _ret = Focas1.cnc_statinfo(_connection.Handle, data);

                    

                if (_ret != Focas1.EW_OK)
                    throw new Exception($"Error {_ret}. Couldn't read mode. Thread Id: {Environment.CurrentManagedThreadId}.");

                Console.WriteLine($"Sending mode {data.aut}. Thread Id: {Environment.CurrentManagedThreadId}");
                short[] info = [data.alarm, data.aut, data.dummy, data.edit, data.emergency, data.motion, data.mstb, data.run, data.tmmode];
                //_connection.Disconnect();

                return info;
            }
        }
        //public List<string> GetAlarm()
        //{
        //    lock (ConnectionService.@lock)
        //    {
        //        Focas1.ODBALMMSG data = new();

        //        short count = 10;

        //        short ret = Focas1.cnc_rdalmmsg(
        //            _connection.Handle,
        //            0,            // tipo 0 = todas las alarmas activas
        //            ref count,
        //            data
        //        );

        //        // Reintento si falla
        //        if (ret != Focas1.EW_OK)
        //        {
        //            Console.WriteLine($"Error {ret}. Reintentando lectura de alarmas...");
        //            _connection.Disconnect();
        //            _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

        //            ret = Focas1.cnc_rdalmmsg(_connection.Handle, 0, ref count, data);
        //        }

        //        if (ret != Focas1.EW_OK)
        //            throw new Exception($"Error {ret}. No se pudieron leer las alarmas.");

        //        List<string> alarms = new();

        //        // Obtener propiedades msg1..msg10 dinámicamente
        //        var props = typeof(Focas1.ODBALMMSG).GetProperties();

        //        foreach (var p in props)
        //        {
        //            if (p.PropertyType == typeof(Focas1.ODBALMMSG_data))
        //            {
        //                var msgData = (Focas1.ODBALMMSG_data)p.GetValue(data);

        //                if (msgData != null && msgData.msg_len > 0)
        //                {
        //                    string msg = msgData.alm_msg?.Trim();
        //                    if (!string.IsNullOrWhiteSpace(msg))
        //                        alarms.Add(msg);
        //                }
        //            }
        //        }

        //        return alarms;
        //    }
        //}




        public int GetFeedrate()
        {
            lock (ConnectionService.@lock)
            {
                Focas1.ODBSPEED data = new();

                short _ret = Focas1.cnc_rdspeed(_connection.Handle, 0, data);
                Console.WriteLine("LLEGAAA HASTA AQUI");

                if (_ret != Focas1.EW_OK)
                {
                    Console.WriteLine($"Error {_ret}. Couldn't read mode. Thread Id: {Environment.CurrentManagedThreadId}. Retrying...");
                    // Thread.Sleep(sleepTime);
                    _connection.Disconnect();
                    _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

                    _ret = Focas1.cnc_rdspeed(_connection.Handle, 0, data);
                }

                Console.WriteLine("LLEGAAA HASTA AQUI 2");

                if (_ret != Focas1.EW_OK)
                    throw new Exception($"Error {_ret}. Couldn't read mode. Thread Id: {Environment.CurrentManagedThreadId}.");

                Console.WriteLine($"Sending feedrate {data.actf.data}. Thread Id: {Environment.CurrentManagedThreadId}");
                return data.actf.data;
            }
        }

        public void SetFeedrate(int feedrate)
        {
            lock (ConnectionService.@lock)
            {
                _connection.Disconnect();
                _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);
                //* Declare variables

                Focas1.IODBPMC0 buf;
                ushort length;
                short _ret;



                //* Write on address 4050 to enable feedrate jog

                buf = new()
                {
                    type_a = 5,
                    type_d = 0,
                    datano_s = 4050,
                    datano_e = 4050,
                    cdata = new byte[1024],
                };

                Array.Copy((byte[])[1], buf.cdata, 1);

                _ret = Focas1.pmc_wrpmcrng(_connection.Handle, 9, buf);

                //if (_ret != Focas1.EW_OK)
                //{
                //    Console.WriteLine($"Error {_ret}. Couldn't write on address 4050. Thread Id: {Environment.CurrentManagedThreadId}. Retrying...");
                //    // Thread.Sleep(sleepTime);
                //    _connection.Disconnect();
                //    _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

                //    _ret = Focas1.pmc_wrpmcrng(_connection.Handle, 9, buf);
                if (_ret == Focas1.EW_OK)
                {
                    Console.WriteLine($"Value {(byte[])[1]} written successfully on address 4050. Thread Id: {Environment.CurrentManagedThreadId}.");
                }
                //}

                //* Write on address 4100 to set feedrate value
                _connection.Disconnect();
                _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

                byte[] feedrateVal = [(byte)feedrate];

                buf = new()
                {
                    type_a = 5,
                    type_d = 0,
                    datano_s = 4100,
                    datano_e = 4100,
                    cdata = new byte[1024],
                };

                Array.Copy(feedrateVal, buf.cdata, feedrateVal.Length);
                length = (ushort)(8 + feedrateVal.Length);

                _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);

                //if (_ret != Focas1.EW_OK)
                //{
                //    Console.WriteLine($"Error {_ret}. Couldn't write on address 4100. Thread Id: {Environment.CurrentManagedThreadId}. Retrying...");
                //    // Thread.Sleep(sleepTime);
                //    _connection.Disconnect();
                //    _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

                //    _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);
                if (_ret == Focas1.EW_OK)
                {
                    Console.WriteLine($"Value {feedrateVal} written successfully on address 4100. Thread Id: {Environment.CurrentManagedThreadId}.");
                }
                //}
            }
        }

        //public int GetTMmode()
        //{
        //    lock (ConnectionService.@lock)
        //    {
        //        Focas1.ODBST data = new();

        //        short _ret = Focas1.cnc_statinfo(_connection.Handle, data);

        //        if (_ret != Focas1.EW_OK)
        //        {
        //            Console.WriteLine($"Error {_ret}. Couldn't read mode. Thread Id: {Environment.CurrentManagedThreadId}. Retrying...");
        //            // Thread.Sleep(sleepTime);
        //            _connection.Disconnect();
        //            _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

        //            _ret = Focas1.cnc_statinfo(_connection.Handle, data);
        //        }

        //        if (_ret != Focas1.EW_OK)
        //            throw new Exception($"Error {_ret}. Couldn't read mode. Thread Id: {Environment.CurrentManagedThreadId}.");

        //        Console.WriteLine($"Sending mode {data.aut}. Thread Id: {Environment.CurrentManagedThreadId}");
        //        return data.tmmode;
        //    }
        //}

        public void SetMode(short mode)
        {
            lock (ConnectionService.@lock)
            {
                _connection.Disconnect();
                _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);
                byte[] value = mode switch
                {
                    3 => [1 << 0],
                    1 => [1 << 1],
                    0 => [1 << 2],
                    4 => [1 << 6],
                    5 => [1 << 4],
                    _ => throw new Exception("Invalid mode.")
                };

                Focas1.IODBPMC0 buf = new()
                {
                    type_a = 5,
                    type_d = 0,
                    datano_s = 4200,
                    datano_e = 4200,
                    cdata = new byte[1024],
                };

                Array.Copy(value, buf.cdata, value.Length);
                ushort length = (ushort)(8 + value.Length);

                short _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);

                //if (_ret != Focas1.EW_OK)
                //{
                //    Console.WriteLine($"Error {_ret}. Couldn't write on address 4200 to set mode. Thread Id: {Environment.CurrentManagedThreadId}. Retrying...");
                //    // Thread.Sleep(sleepTime);
                //    _connection.Disconnect();
                //    _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

                //    _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);
                if (_ret == Focas1.EW_OK)
                {
                    Console.WriteLine($"Value {string.Join(", ", value)} written successfully on address 4200 to set mode. Thread Id: {Environment.CurrentManagedThreadId}.");
                }
                //}
            }
        }

        public void SetRapidTraverse(short rapidTraverse)
        {
            lock (ConnectionService.@lock)
            {
                _connection.Disconnect();
                _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);
                byte[] value = rapidTraverse switch
                {
                    0 => [1 << 0],
                    25 => [1 << 1],
                    50 => [1 << 2],
                    100 => [1 << 3],

                    _ => throw new Exception("Invalid rapid traverse value.")
                };

                Focas1.IODBPMC0 buf = new()
                {
                    type_a = 5,
                    type_d = 0,
                    datano_s = 4600,
                    datano_e = 4600,
                    cdata = new byte[1024],
                };

                Array.Copy(value, buf.cdata, value.Length);
                ushort length = (ushort)(8 + value.Length);

                short _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);

                //if (_ret != Focas1.EW_OK)
                //{
                //    Console.WriteLine($"Error {_ret}. Couldn't write on address 4200 to set mode. Thread Id: {Environment.CurrentManagedThreadId}. Retrying...");
                //    // Thread.Sleep(sleepTime);
                //    _connection.Disconnect();
                //    _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

                //    _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);
                if (_ret == Focas1.EW_OK)
                {
                    Console.WriteLine($"Value {string.Join(", ", value)} written successfully on address 4200 to set mode. Thread Id: {Environment.CurrentManagedThreadId}.");
                }
                //}
            }
        }

        public void StartCycle(bool value)
        {
            lock (ConnectionService.@lock)
            {
                _connection.Disconnect();
                _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);
                byte[] writeValue;

                if (value) { writeValue = [1 << 0]; } else { writeValue = [0]; }

                Focas1.IODBPMC0 buf = new()
                {
                    type_a = 5,
                    type_d = 0,
                    datano_s = 4400,
                    datano_e = 4400,
                    cdata = new byte[1024],
                };

                Array.Copy(writeValue, buf.cdata, writeValue.Length);
                ushort length = (ushort)(8 + writeValue.Length);

                short _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);

                //if (_ret != Focas1.EW_OK)
                //{
                //    Console.WriteLine($"Error {_ret}. Couldn't write on address 4200 to set mode. Thread Id: {Environment.CurrentManagedThreadId}. Retrying...");

                //    _connection.Disconnect();
                //    _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

                //    _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);
                if (_ret == Focas1.EW_OK)
                {
                    Console.WriteLine($"Value {string.Join(", ", writeValue)} written successfully on address 4200 to set mode. Thread Id: {Environment.CurrentManagedThreadId}.");
                }
                //}


            }
        }

        public void StopCycle(bool value)
        {
            lock (ConnectionService.@lock)
            {
                _connection.Disconnect();
                _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);
                byte[] writeValue;

                if (value) { writeValue = [1 << 1]; } else { writeValue = [0]; }

                Focas1.IODBPMC0 buf = new()
                {
                    type_a = 5,
                    type_d = 0,
                    datano_s = 4400,
                    datano_e = 4400,
                    cdata = new byte[1024],
                };

                Array.Copy(writeValue, buf.cdata, writeValue.Length);
                ushort length = (ushort)(8 + writeValue.Length);

                short _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);

                //if (_ret != Focas1.EW_OK)
                //{
                //    Console.WriteLine($"Error {_ret}. Couldn't write on address 4200 to set mode. Thread Id: {Environment.CurrentManagedThreadId}. Retrying...");

                //    _connection.Disconnect();
                //    _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

                //    _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);
                if (_ret == Focas1.EW_OK)
                {
                    Console.WriteLine($"Value {string.Join(", ", writeValue)} written successfully on address 4200 to set mode. Thread Id: {Environment.CurrentManagedThreadId}.");
                }
                //}


            }
        }

        public void Reset(bool value)
        {
            lock (ConnectionService.@lock)
            {
                _connection.Disconnect();
                _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);
                byte[] writeValue;

                if (value) { writeValue = [1 << 2]; } else { writeValue = [0]; }

                Focas1.IODBPMC0 buf = new()
                {
                    type_a = 5,
                    type_d = 0,
                    datano_s = 4400,
                    datano_e = 4400,
                    cdata = new byte[1024],
                };

                Array.Copy(writeValue, buf.cdata, writeValue.Length);
                ushort length = (ushort)(8 + writeValue.Length);

                short _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);

                //if (_ret != Focas1.EW_OK)
                //{
                //    Console.WriteLine($"Error {_ret}. Couldn't write on address 4200 to set mode. Thread Id: {Environment.CurrentManagedThreadId}. Retrying...");

                //    _connection.Disconnect();
                //    _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

                //    _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);
                if (_ret == Focas1.EW_OK)
                {
                    Console.WriteLine($"Value {string.Join(", ", writeValue)} written successfully on address 4200 to set mode. Thread Id: {Environment.CurrentManagedThreadId}.");
                }
                //}


            }
        }
        public void Home(bool value)
        {
            lock (ConnectionService.@lock)
            {
                _connection.Disconnect();
                _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);
                byte[] writeValue;

                if (value) { writeValue = [1 << 3]; } else { writeValue = [0]; }

                Focas1.IODBPMC0 buf = new()
                {
                    type_a = 5,
                    type_d = 0,
                    datano_s = 4400,
                    datano_e = 4400,
                    cdata = new byte[1024],
                };

                Array.Copy(writeValue, buf.cdata, writeValue.Length);
                ushort length = (ushort)(8 + writeValue.Length);

                short _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);

                //if (_ret != Focas1.EW_OK)
                //{
                //    Console.WriteLine($"Error {_ret}. Couldn't write on address 4200 to set mode. Thread Id: {Environment.CurrentManagedThreadId}. Retrying...");

                //    _connection.Disconnect();
                //    _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

                //    _ret = Focas1.pmc_wrpmcrng(_connection.Handle, length, buf);
                if (_ret == Focas1.EW_OK)
                {
                    Console.WriteLine($"Value {string.Join(", ", writeValue)} written successfully on address 4200 to set mode. Thread Id: {Environment.CurrentManagedThreadId}.");
                }
                //}


            }
        }

        public string GetMainProgram()
        {
            lock (ConnectionService.@lock)
            {
                //try
                //{
                    _connection.Disconnect();
                    _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);
                    // cantidad máxima de caracteres a leer
                    ushort length = 512;
                    short blknum;              // bloques leídos
                    byte[] buffer = new byte[length];   // donde se guardará el programa

                    Console.WriteLine("Reading executing program...");

                    short ret = Focas1.cnc_rdexecprog(
                        _connection.Handle,
                        ref length,         // in/out
                        out blknum,         // out
                        buffer              // out
                    );

                    // Si da error por timeout (-8), reconectar y reintentar
                    //if (ret == -8)
                    //{
                    //    Console.WriteLine($"Error {ret}. Retrying...");
                    //    _connection.Disconnect();
                    //    _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

                    //    ret = Focas1.cnc_rdexecprog(
                    //        _connection.Handle,
                    //        ref length,
                    //        out blknum,
                    //        buffer
                    //    );
                    //}

                    if (ret != Focas1.EW_OK)
                        throw new Exception($"Error {ret}. Could not read executing program.");

                    // Convertir a string según bytes realmente leídos (length cambia)
                    string program = Encoding.ASCII.GetString(buffer, 0, length);

                    Console.WriteLine($"Executing program read OK. Blocks: {blknum}, Length: {length}");

                    return program;
                //}
                //catch (Exception ex)
                //{
                //    throw new Exception($"Unexpected error reading executing program: {ex.Message}");
                //}
            }
        }


        public string[] GetPrograms()
        {
            Console.WriteLine("Entra al metodooo");
            lock (ConnectionService.@lock)
            {
                Focas1.PRGDIR data = new();

                short type = 1;
                short start = 1;
                short end = 9999;
                ushort length = 32768;

                short _ret = Focas1.cnc_rdprogdir(
                    _connection.Handle,
                    type,
                    start,
                    end,
                    length,
                    data
                );

                Console.WriteLine($"El primer return es {_ret}");

                if (_ret != Focas1.EW_OK)
                {
                    Console.WriteLine($"Error {_ret}. Couldn't read list of programs. Thread Id: {Environment.CurrentManagedThreadId}. Retrying...");
                    // Thread.Sleep(sleepTime);
                    _connection.Disconnect();
                    _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

                    _ret = Focas1.cnc_rdprogdir(
                    _connection.Handle,
                    type,
                    start,
                    end,
                    length,
                    data
                    );

                    Console.WriteLine($"El segundo return es {_ret}");
                }



                if (_ret != Focas1.EW_OK)
                    throw new Exception($"Error {_ret}. Couldn't read list of programs. Thread Id: {Environment.CurrentManagedThreadId}.");

                // return data.prg_data.ToString();

                Console.WriteLine($"Sending list of programs. Thread Id: {Environment.CurrentManagedThreadId}");
                // Convertir char[] a string legible
                string cadena = new(data.prg_data);
                cadena = cadena.Trim('\0');



                // Opcional: dividir por salto de línea
                string[] programas = cadena.Split('\n');


                return programas;
            }
        }

        public string GetProgram(short programNum)
        {
            lock (ConnectionService.@lock)
            {
                short _ret = Focas1.cnc_upstart(_connection.Handle, programNum);

                if (_ret != Focas1.EW_OK)
                {
                    Console.WriteLine($"Error {_ret}. Couldn't execute cnc_upstart. Thread Id: {Environment.CurrentManagedThreadId}. Retrying...");

                    _connection.Disconnect();
                    _connection.Connect(_connection.Ip, _connection.Port, _connection.Timeout);

                    _ret = Focas1.cnc_upstart(_connection.Handle, programNum);
                }

                StringBuilder program = new();
                ushort len = 256;

                Focas1.ODBUP data = new() { data = new char[256] };

                while (true)
                {
                    _ret = Focas1.cnc_upload(_connection.Handle, data, ref len);

                    if (_ret == 2)
                    {
                        Console.WriteLine($"Error {_ret}. Data block length error. Thread Id: {Environment.CurrentManagedThreadId}.");
                        break;
                    }

                    string block = new string(data.data).TrimEnd('\0');
                    program.Append(block);
                }

                Focas1.cnc_upend(_connection.Handle);

                return Format(program.ToString());
            }
        }

        private static string Format(string program)
        {
            // Normalizar saltos de línea
            program = program.Replace("\r", "").Replace("\n", "\n");

            // Separar líneas
            var lines = program.Split('\n', StringSplitOptions.RemoveEmptyEntries);

            StringBuilder formatted = new();

            foreach (var line in lines)
            {
                string cleanLine = line.Trim();

                if (string.IsNullOrWhiteSpace(cleanLine))
                    continue;

                // Insertar espacios entre letras y números o entre comandos (G, M, X, Y, Z, T, F, S, N)
                cleanLine = System.Text.RegularExpressions.Regex.Replace(
                    cleanLine,
                    @"(?<=[A-Z0-9\]])(?=[A-Z])",
                    " "
                );

                // Asegurar punto y coma al final
                if (!cleanLine.EndsWith(";"))
                    cleanLine += ";";

                formatted.AppendLine(cleanLine);
            }

            return formatted.ToString();
        }



    }
}
