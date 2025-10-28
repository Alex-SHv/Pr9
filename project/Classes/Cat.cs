namespace Test
{
    public class Cat : IMove, IJump
	{
		public Cat()
		{
		}

        public void MoveDown()
        {
            Console.WriteLine("Cat move down");
        }

        public void JumpLeft()
        {
            Console.WriteLine("Cat jump left");
        }

        public void JumpRight()
        {
            Console.WriteLine("Cat jump right");
        }

        public void JumpUp()
        {
            Console.WriteLine("Cat jump up");
        }

        public void MoveLeft()
        {
            Console.WriteLine("Cat move left");
        }

        public void MoveRight()
        {
            Console.WriteLine("Cat move right");
        }

        public void MoveUp()
        {
            Console.WriteLine("Cat move up");
        }
    }
}

