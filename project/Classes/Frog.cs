namespace Test
{
	public class Frog : IJump
	{
		public Frog()
		{
		}

        public void JumpLeft()
        {
            Console.WriteLine("Frog jump left on 1 position");
        }

        public void JumpRight()
        {
            Console.WriteLine("Frog jump right on 1 position");
        }

        public void JumpUp()
        {
            Console.WriteLine("Frog jump up");
        }
    }
}

