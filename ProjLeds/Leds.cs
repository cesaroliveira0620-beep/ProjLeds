namespace ProjLeds
{
    internal class Leds
    {
        private byte status;

        public Leds()
        {
            this.status = 0;
        }

        public Leds(byte status)
        {
            this.status = status;
        }

        private int BitDoLed(int led)
        {
            return (int)Math.Pow(2, led - 1);
        }

        public void acender(int led)
        {
            if (led < 1 || led > 8) return;
            this.status = (byte)(this.status | BitDoLed(led));
        }

        public void apagar(int led)
        {
            if (led < 1 || led > 8) return;
            this.status = (byte)(this.status & ~BitDoLed(led));
        }

        public byte getStatus()
        {
            return this.status;
        }

        public bool getStatus(int led)
        {
            if (led < 1 || led > 8) return false;
            return (this.status & BitDoLed(led)) != 0;
        }
    }
}