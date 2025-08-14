using System;
namespace WareHouse_Management_System
{
	public class DuplicateItemException : Exception
	{
		public DuplicateItemException(string message) : base(message)
		{

		}
	}

	public class ItemNotFoundException : Exception
	{
		public ItemNotFoundException(string message) : base(message)
		{

		}
	}

    public class InvalidQualityException : Exception
    {
        public InvalidQualityException(string message) : base(message)
        {

        }
    }
}

