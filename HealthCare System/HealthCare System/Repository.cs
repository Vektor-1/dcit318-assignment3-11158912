using System;
using System.Collections.Generic;
using System.Linq;

namespace HealthCare_System
{
	public class Repository<T>
	{
		public List<T> items = new();

		public void Add(T item)
		{
			items.Add(item);
		}

		public List<T> GetAll()
		{
			return items;
		}

		public T? GetById(Func<T, bool> predicate)
		{
			return items.FirstOrDefault(predicate);
		}

		public bool Remove(Func<T, bool> predicate)
		{
			var item = items.FirstOrDefault(predicate);
			if (item != null)
			{
				items.Remove(item);
				return true;
			}
			return false;
		}
	}
}

