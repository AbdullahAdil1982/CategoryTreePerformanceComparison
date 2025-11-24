using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task_1.Models;

namespace Task_1.Data
{
    public static class TreeBuilder
    {
        public static List<Category> BuildTree(List<Category> flat)
        {
            var lookup = flat.ToDictionary(c => c.Id);
            List<Category> roots = new();

            foreach (var c in flat)
            {
                if (c.ParentId == null)
                {
                    roots.Add(c);
                }
                else
                {
                    lookup[c.ParentId.Value].Children.Add(c);
                }
            }

            return roots;
        }

        public static void PrintTree(List<Category> nodes, string indent = "")
        {
            foreach (var n in nodes)
            {
                Console.WriteLine(indent + "- " + n.Name);
                PrintTree(n.Children, indent + "  ");
            }
        }
    }
}
