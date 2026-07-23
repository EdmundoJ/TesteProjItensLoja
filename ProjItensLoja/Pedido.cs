using System;
using System.Collections.Generic;

namespace ProjItensLoja
{
    public class Pedido
    {
        public long Id { get; set; }
        public string Cliente { get; set; }
        public List<ItemPedido> ItemCarrinho { get; set; } = new List<ItemPedido>();

        public bool AdicionarItem(ItemPedido item)
        {
            if (item == null || item.Quantidade <= 0 || item.PrecoUnitario <= 0 || string.IsNullOrEmpty(item.Descricao))
            {
                return false;
            }

            ItemCarrinho.Add(item);
            return true;
        }

        public decimal CalcularTotal()
        {
            decimal total = 0;
            foreach (var item in ItemCarrinho)
            {
                total += item.Quantidade * item.PrecoUnitario;
            }
            return total;
        }

        public void Exibir()
        {
            if (ItemCarrinho == null || ItemCarrinho.Count == 0)
            {
                Console.WriteLine("O carrinho de compras está vazio.");
            }
            else
            {
                Console.WriteLine($"--- PEDIDO DE {Cliente?.ToUpper()} (ID: {Id}) ---");
                Console.WriteLine("------------------------------------------------");

                foreach (var item in ItemCarrinho)
                {
                    decimal subtotal = item.Quantidade * item.PrecoUnitario;
                    Console.WriteLine($"Item: {item.Descricao}");
                    Console.WriteLine($"Qtd: {item.Quantidade} x R$ {item.PrecoUnitario:F2} | Subtotal: R$ {subtotal:F2}");
                    Console.WriteLine("------------------------------------------------");
                }

                Console.WriteLine($"TOTAL DO PEDIDO: R$ {CalcularTotal():F2}");
            }

            Console.WriteLine("\nPressione Enter para voltar ao menu...");
            Console.ReadLine();
        }
    }
}