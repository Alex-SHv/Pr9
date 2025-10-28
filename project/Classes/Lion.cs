namespace Test
{
    public class Lion : IMove
	{
		public Lion()
		{
		}

        public void MoveDown()
        {
            Console.WriteLine("Lion move down");
        }

        public void MoveLeft()
        {
            Console.WriteLine("Lion move left");
        }

        public void MoveRight()
        {
            Console.WriteLine("Lion move right");
        }

        public void MoveUp()
        {
            Console.WriteLine("Lion move up");
        }
    }
}

