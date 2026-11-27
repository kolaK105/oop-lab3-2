using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Lab32_Variant7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("=== 1. Узагальнена колекція List<Vector> ===");
            List<Vector> genericList = new List<Vector>
            {
                new Vector("Червоний", 3, 4),
                new Vector("Синій", 6, 8),
                new Vector("Зелений", 5, 12)
            };
            genericList.Add(new Vector("Жовтий", 8, 15));
            genericList[1].IncreaseBySegment(5);
            Vector? foundInList = genericList.Find(v => v.LineColor == "Зелений");
            Console.WriteLine("Знайдено: " + (foundInList != null ? foundInList.GetInfo() : "немає"));
            genericList.RemoveAt(0);
            foreach (Vector v in genericList)
                Console.WriteLine(v.GetInfo());

            Console.WriteLine("\n=== 2. Звичайна колекція ArrayList ===");
            ArrayList nonGenericList = new ArrayList();
            nonGenericList.Add(new Vector("Червоний", 3, 4));
            nonGenericList.Add(new Vector("Синій", 6, 8));
            nonGenericList.Add(new Vector("Зелений", 5, 12));
            nonGenericList.Add(new Vector("Чорний", 1, 1));
            ((Vector)nonGenericList[0]!).LineColor = "Білий";
            nonGenericList.RemoveAt(2);
            foreach (object obj in nonGenericList)
            {
                if (obj is Vector vec)
                    Console.WriteLine(vec.GetInfo());
            }

            Console.WriteLine("\n=== 3. Звичайний масив Vector[] ===");
            Vector[] array = new Vector[3]
            {
                new Vector("Червоний", 3, 4),
                new Vector("Синій", 6, 8),
                new Vector("Зелений", 5, 12)
            };
            // Додавання елемента у масив через перестворення
            Vector[] expanded = new Vector[array.Length + 1];
            Array.Copy(array, expanded, array.Length);
            expanded[3] = new Vector("Фіолетовий", 9, 12);
            array = expanded;
            // Оновлення
            array[0].X = 10;
            // Пошук
            Vector? foundInArray = Array.Find(array, v => v.LineColor == "Синій");
            Console.WriteLine("Знайдено в масиві: " + (foundInArray != null ? foundInArray.GetInfo() : "немає"));
            // Видалення елемента з індексом 1
            Vector[] reduced = new Vector[array.Length - 1];
            for (int i = 0, j = 0; i < array.Length; i++)
            {
                if (i != 1) reduced[j++] = array[i];
            }
            array = reduced;
            for (int i = 0; i < array.Length; i++)
                Console.WriteLine(array[i].GetInfo());

            Console.WriteLine("\n=== 4. Узагальнене бінарне дерево BinaryTree<Vector> (Preorder) ===");
            BinaryTree<Vector> tree = new BinaryTree<Vector>();
            tree.Add(new Vector("Синій", 6, 8));     // довжина 10
            tree.Add(new Vector("Червоний", 3, 4));  // довжина 5
            tree.Add(new Vector("Зелений", 5, 12));  // довжина 13
            tree.Add(new Vector("Жовтий", 1, 1));    // довжина 1.41

            tree.TraversePreorder(v => Console.WriteLine(v.GetInfo()));
        }
    }
}