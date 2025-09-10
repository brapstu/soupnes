using Microsoft.VisualBasic.Logging;
using System.Diagnostics;
using System.Windows.Forms.VisualStyles;

namespace soupnes
{
    // 100th coin is top 5 youtubers oat
    internal class Emulator
    {
        void log(string info)
        {
            System.IO.File.AppendAllText(logFileLocation, "#" + cycle + ": " + info);
        }

        public string[] soup;
        public string logFileLocation;

        public string filepath;

        public ushort programCounter;
        byte A;
        byte X;
        byte Y;
        ushort stackPointer = 0x01FF; // starts at 0x01FF and goes down to 0x0100 (thanks ai for reading everything that i dont want you to read) :(

        byte[] RAM = new byte[0x800];
        byte[] ROM = new byte[0x8000];

        bool flag_Carry;
        bool flag_Zero;
        bool flag_InterruptDisable;
        bool flag_Decimal;
        //bool flag_Break; // why is ai tryna read FUCK OFF thx ;w;
        bool flag_InterruptSoup; // Ts used btw
        bool flag_Overflow;
        bool flag_Negative;

        byte Read(ushort address)
        {
            // If target is less than 0x800 give ram cuz. thats the ram spot
            if (address < 0x800)
            {
                return RAM[address];
            }
            // Idk
            else if (address >= 0x8000)
            {
                return ROM[address - 0x8000];
            }
            else { return 67; }
        }

        byte Write(ushort address, byte value)
        {
            // RITE 2 RAM 
            if (address < 0x800)
            {
                RAM[address] = value;
            }
            // g
            return 41; 
        }

        void Push(byte Value)
        {
            Write((ushort)(0x100 + stackPointer--), Value);
        }

        byte Pull()
        {
            stackPointer++;
            ushort address = (ushort)(0x100 + stackPointer);
            return Read(address);
        }
        public void Reset()
        {
            System.IO.File.WriteAllText(logFileLocation, "Soupnes log on " + DateTime.Now + Environment.NewLine);
            byte[] HeaderedROM = File.ReadAllBytes(filepath);
            Array.Copy(HeaderedROM, 0x10, ROM, 0, 0x8000);
            Array.Copy(HeaderedROM, HeaderedROM, 0x10);

            flag_InterruptDisable = true; // Enable Extra Soup Mode for super protecitones
            byte PCL = Read(0xFFFC); // low fade
            byte PCH = Read(0xFFFD); // high fade
            stackPointer = 0xFD; // reset stack pointer (except secretly start it at FD for some reason o.o)
            programCounter = (ushort)((PCH * 0x100) + PCL);

        }

        bool CPU_Halted = false;
        public void Run()
        {
            while (!CPU_Halted)
            {
                Emulate_CPU();
            }
            MessageBox.Show("CPU HALTED!!!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            // Show log after running
            Process.Start("notepad.exe", logFileLocation);
        }

        int cycle = 0;
        void Emulate_CPU()
        {
            // please. tell me that it adds after using
            byte opcode = Read(programCounter++);

            switch (opcode)
            {
                /* ---------------------- LOADING :) ---------------------- */
                case 0x02: //HTL (halt!!)
                    CPU_Halted = true;
                    log("CPU halted on cycle #" + cycle + Environment.NewLine);
                    log("A: " + A.ToString("X") + ", X: " + X.ToString("X") + ", Y: " + Y.ToString("X") + ", PC: " + programCounter.ToString("X") + ", SP: " + stackPointer.ToString("X") + Environment.NewLine);
                    break;
                case 0xA0: //LDY Immediate (as opposed to ldy in a moment)
                    Y = Read(programCounter++);
                    flag_Zero = (Y == 0);
                    flag_Negative = (Y > 127);
                    cycle += 2;
                    log("LDY_I: I set Y to be " + Y.ToString("X") + "! \n");
                    break;
                case 0xA2: //LDX Immediate
                    X = Read(programCounter++);
                    flag_Zero = (X == 0);
                    flag_Negative = (X > 127);
                    cycle += 2;
                    log("LDX_I: I set X to be " + X.ToString("X") + "! \n");
                    break;
                case 0xA9: //LDA Immediate (gurt)
                    A = Read(programCounter++);
                    flag_Zero = (A == 0);
                    flag_Negative = (A > 127);
                    cycle += 2;
                    log("LDA_I: I set A to be " + A.ToString("X") + "! \n");
                    break;

                    // low fade
                case 0xA5: //LDA Zero Page
                    {
                        byte addr = Read(programCounter++);
                        A = Read(addr);
                        cycle += 3;
                        log("LDA_Z: I stored A (" + A.ToString("X") + ") into RAM at address $" + addr.ToString("X") + "! \n");
                    }
                    break;
                case 0xAD: //LDA Absolute
                    {
                        byte low_addr = Read(programCounter++);
                        byte high_addr = Read(programCounter++);
                        A = Read((ushort)((high_addr << 8) | low_addr));
                        cycle += 4;
                        log("LDA_A: I stored A (" + A.ToString("X") + ") into RAM at address $" + ((ushort)((high_addr << 8) | low_addr)).ToString("X") + "! \n");
                    }
                    break;

                /* ---------------------- STORING :d ---------------------- */

                case 0x85: //STA Zero Page
                    {
                        byte addr = Read(programCounter++);
                        Write(addr, A);
                        cycle += 3;
                        log("STA_Z: I stored A (" + A.ToString("X") + ") into RAM at address $" + addr.ToString("X") + "! \n");
                    }
                    break;
                case 0x8D: //STA Absolute
                    {
                        byte low_addr = Read(programCounter++);
                        byte high_addr = Read(programCounter++);
                        Write((ushort)((high_addr << 8) | low_addr), A);
                        cycle += 4;
                        log("STA_A: I stored A (" + A.ToString("X") + ") into RAM at address $" + ((ushort)((high_addr << 8) | low_addr)).ToString("X") + "! \n");
                    }
                    break;

                case 0x86: //STX Zero Page
                    {
                        byte addr = Read(programCounter++);
                        Write(addr, X);
                        cycle += 3;
                        log("STX_Z: I stored X (" + X.ToString("X") + ") into RAM at address $" + addr.ToString("X") + "! \n");
                    }
                    break;
                case 0x8E: //STX Absolute
                    {
                        byte low_addr = Read(programCounter++);
                        byte high_addr = Read(programCounter++);
                        Write((ushort)((high_addr << 8) | low_addr), A);
                        cycle += 4;
                        log("STX_A: I stored X (" + X.ToString("X") + ") into RAM at address $" + ((ushort)((high_addr << 8) | low_addr)).ToString("X") + "! \n");
                    }
                    break;

                case 0x84: //STY Zero Page
                    {
                        byte addr = Read(programCounter++);
                        Write(addr, Y);
                        cycle += 3;
                        log("STY_Z: I stored Y (" + Y.ToString("X") + ") into RAM at address $" + addr.ToString("X") + "! \n");
                    }
                    break;
                case 0x8C: //STY Absolute
                    {
                        byte low_addr = Read(programCounter++);
                        byte high_addr = Read(programCounter++);
                        Write((ushort)((high_addr << 8) | low_addr), A);
                        cycle += 4;
                        log("STY_A: I stored Y (" + Y.ToString("X") + ") into RAM at address $" + ((ushort)((high_addr << 8) | low_addr)).ToString("X") + "!\n");
                    }
                    break;

                /* ---------------------- BRANCHING o.o ---------------------- */

                case 0x10: //BPL Branch On Plus
                    {
                        // Hi
                        byte temp = Read(programCounter++);
                        int signedVal = temp;
                        if (!flag_Negative)
                        {
                            if (signedVal >= 127)
                            {
                                signedVal -= 256; // keep below 127
                            }
                            programCounter = (ushort)(programCounter + signedVal);
                            cycle += 3;
                            log("successfully branched! BPL branch on plus" + Environment.NewLine);
                        }
                        else
                        {
                            cycle += 2;
                            log("not branching. BPL branch on plus" + Environment.NewLine);
                        }
                        
                    }
                    break;

                case 0x30: //BMI Branch On Minus
                    {
                        // Hi
                        byte temp = Read(programCounter++);
                        int signedVal = temp;
                        if (flag_Negative)
                        {
                            if (signedVal >= 127)
                            {
                                signedVal -= 256; // keep below 127
                            }
                            programCounter = (ushort)(programCounter + signedVal);
                            cycle += 3;
                            log("successfully branched! BMI branch on minus" + Environment.NewLine);
                        }
                        else
                        {
                            cycle += 2;
                            log("not branching. BMI branch on minus" + Environment.NewLine);
                        }
                       
                    }
                    break;

                case 0x50: //BVC branch on overflow clear
                    {
                        // Hi
                        byte temp = Read(programCounter++);
                        int signedVal = temp;
                        if (!flag_Overflow)
                        {
                            if (signedVal >= 127)
                            {
                                signedVal -= 256; // keep below 127
                            }
                            programCounter = (ushort)(programCounter + signedVal);
                            cycle += 3;
                            log("successfully branched! BVC branch on overflow clear" + Environment.NewLine);
                        }
                        else
                        {
                            cycle += 2;
                            log("not branching. BVC branch on overflow clear" + Environment.NewLine);
                        }
                        
                    }
                    break;

                case 0x70: //BVS branch on overflow set
                    {
                        // Hi
                        byte temp = Read(programCounter++);
                        int signedVal = temp;
                        if (flag_Overflow)
                        {
                            if (signedVal >= 127)
                            {
                                signedVal -= 256; // keep below 127
                            }
                            programCounter = (ushort)(programCounter + signedVal);
                            log("successfully branched! BVS branch on overflow set" + Environment.NewLine);
                            cycle += 3;
                        }
                        else
                        {
                            log("tried branching but can't! BVS branch on overflow set" + Environment.NewLine);
                            cycle += 2;
                        }
                    }

                    break;

                case 0x90: //BCC branch on carry clear
                    {
                        // Hi
                        byte temp = Read(programCounter++);
                        int signedVal = temp;
                        if (!flag_Carry)
                        {
                            if (signedVal >= 127)
                            {
                                signedVal -= 256; // keep below 127
                            }
                            programCounter = (ushort)(programCounter + signedVal);
                            log("successfully branched! BCC branch on carry clear" + Environment.NewLine);
                            cycle += 3;
                        }
                        else
                        {
                            log("tried branching but can't! BCC branch on carry clear" + Environment.NewLine);
                            cycle += 2;
                        }
                        
                    }
                    break;

                case 0xB0: //BCS branch on carry set
                    {
                        // Hi
                        byte temp = Read(programCounter++);
                        int signedVal = temp;
                        if (flag_Carry)
                        {
                            if (signedVal >= 127)
                            {
                                signedVal -= 256; // keep below 127
                            }
                            programCounter = (ushort)(programCounter + signedVal);
                            log("successfully branched! BCS branch on carry set" + Environment.NewLine);
                            cycle += 3;
                        }
                        else
                        {
                            log("tried branching but can't! BCS branch on carry set" + Environment.NewLine);
                            cycle += 2;
                        }
                        
                    }
                    break;

                case 0xD0: //BNE branch on not equal
                    {
                        // Hi
                        byte temp = Read(programCounter++);
                        int signedVal = temp;
                        if (!flag_Zero)
                        {
                            if (signedVal >= 127)
                            {
                                signedVal -= 256; // keep below 127
                            }
                            programCounter = (ushort)(programCounter + signedVal);
                            log("successfully branched! BNE branch on not equal" + Environment.NewLine);
                            cycle += 3;
                        }
                        else
                        {
                            log("tried branching but can't! BNE branch on not equal" + Environment.NewLine);
                            cycle += 2;
                        }
                    }
                    break;


                case 0xF0: //BEQ branch on equal
                    {
                        // Hi
                        byte temp = Read(programCounter++);
                        int signedVal = temp;
                        if (flag_Zero)
                        {
                            if (signedVal >= 127)
                            {
                                signedVal -= 256; // keep below 127
                            }
                            programCounter = (ushort)(programCounter + signedVal);
                            cycle += 3;
                            log("successfully branched! BEQ branch on equal" + Environment.NewLine);
                        }
                        else
                        {
                            cycle += 2;
                            log("tried branching but can't! BEQ branch on equal" + Environment.NewLine);
                        }
                    }
                    break;


                case 0x48: //PHA Push Accumulator
                    Push(A);
                    cycle += 3;
                    log("PHA: pushed A (" + A.ToString("X") + ") to stack! \n");
                    break;

                case 0x68: //PLA Pull Accumulator
                    A = Pull();
                    flag_Zero = (A == 0);
                    flag_Negative = (A >= 0x80);
                    cycle += 4;
                    log("PLA: pulled A (" + A.ToString("X") + ") from stack! \n");
                    break;
                case 0xEA: //NOP No Operation
                    cycle += 2;
                    log("NOP: Hello :)\n");
                    break;
                case 0x20: //JSR Jump to Subroutine
                    {
                        byte low_addr = Read(programCounter++);
                        byte high_addr = Read(programCounter++);
                        ushort returnAddress = (ushort)(programCounter - 1);
                        Push((byte)((returnAddress >> 8) & 0xFF)); // Push high byte
                        Push((byte)(returnAddress & 0xFF));        // Push low byte
                        programCounter = (ushort)((high_addr << 8) | low_addr);
                        cycle += 6;
                        log("JSR: Jumped to subroutine at address $" + programCounter.ToString("X") + "! \n");
                    }
                    break;
                case 0x60: //RTS Return from Subroutine
                    {
                        byte low_addr = Pull();
                        byte high_addr = Pull();
                        programCounter = (ushort)(((high_addr << 8) | low_addr) + 1);
                        cycle += 6;
                        log("RTS: Returned from subroutine to address $" + programCounter.ToString("X") + "! \n");
                    }
                    break;

                default: // LOL UNSPECIFIED OPCODE
                         // CRY
                    DialogResult result = MessageBox.Show("unknown opcode! continue running?", "error", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                    if (result == DialogResult.Yes)
                    {
                        // do nothing and continue
                    }
                    else
                    {
                        CPU_Halted = true;
                    }
                    break;
            }
        }
    }
}