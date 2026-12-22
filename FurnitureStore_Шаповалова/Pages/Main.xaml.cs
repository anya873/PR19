using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using FurnitureStore_Шаповалова.Classes;

namespace FurnitureStore_Шаповалова.Pages
{
    public partial class Main : Page
    {
        public List<Item> items = new List<Item>();

        public Main()
        {
            InitializeComponent();

            items.Add(new Item("Кровать", 15000, "bed.jpg"));
            items.Add(new Item("Стул", 3500, "chair.jpg"));
            items.Add(new Item("Диван", 28000, "divan.jpg"));
            items.Add(new Item("Комод", 12000, "komod.jpg"));
            items.Add(new Item("Стол", 8000, "stol.jpg"));

            LoadItems();
            UpdateCartButton();
        }

        public void LoadItems()
        {
            parent.Children.Clear();
            foreach (Item item in items)
            {
                parent.Children.Add(new Elements.Item(item));
            }
        }

        public void UpdateCartButton()
        {
            btnCart.Content = $"Корзина ({Korzina.TotalCount})";
        }

        private void btnCart_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                $"Товаров: {Korzina.TotalCount} шт.\n" +
                $"Общая стоимость: {Korzina.TotalSum} р.",
                "Корзина");
        }
    }
}