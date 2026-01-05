using Projet_UAA6_Exam.BusinessExceptions;
using Projet_UAA6_Exam.Models;
using System.Diagnostics.CodeAnalysis;


namespace Projet_UAA6_Exam.Services
{
    public class CartService
    {
        // Liste privée contenant les éléments du panier (produit + quantité)
        // Elle est initialisée vide lors de la création du service
        private List<CartItem> cartItems=new List<CartItem>();


        /// <summary>
        /// Propriété en lecture seule permettant d'accéder aux éléments du panier
        /// sans autoriser leur modification directe depuis l'extérieur.
        /// </summary>
        public IReadOnlyList<CartItem> Items
        {
           get { return cartItems; }
        }


        /// <summary>
        /// Ajoute un produit au panier avec une quantité donnée.
        /// Si le produit existe déjà dans le panier, la quantité est incrémentée.
        /// </summary>
        /// <param name="product">Produit à ajouter</param>
        /// <param name="quantity">Quantité à ajouter</param>
        /// <exception cref="ArgumentException">
        /// Levée si la quantité est inférieure ou égale à zéro
        /// </exception>
        public void AddProduct(Product product, int quantity)
        {
            // Indique si le produit est déjà présent dans le panier
            bool isPresent =false;

            // Vérification de la validité de la quantité

            if (quantity<=0) throw new ArgumentException();

            // Parcours des éléments du panier

            foreach (CartItem item in cartItems)
                {
                    if (item.Product == product)
                    {
                       isPresent = true;
                    // Ajout de la quantité au produit déjà existant
                    item.Quantity += quantity;
                    }
                }
            // Si le produit n'est pas encore présent dans le panier
            if (!isPresent)
            {
                // Création d'un nouvel élément de panier
                CartItem carItem = new CartItem()
                {
                    Product = product,
                    Quantity = quantity
                };
                // Ajout de l'élément dans la liste
                cartItems.Add(carItem);
            }
            }
          
        // Suppression d'un produit dans un panier 
        public void RemoveProduct(Product product, int quantity)
        {
            // Recherche du produit dans le panier à partir de son identifiant

            CartItem? cartItem= cartItems.FirstOrDefault(item=>item.Product.Id == product.Id);
            // Si le produit n'est pas trouvé, on lève une exception métier
            if (cartItem == null)
            {
                throw new ProductNotFoundException();
            }
            // Si la quantité dans le panier est supérieure à la quantité à retirer

            if (cartItem.Quantity > quantity)
            {
                // On décrémente simplement la quantité
                cartItem.Quantity -= quantity;
            }
            else
            {
                // Sinon, on supprime complètement le produit du panier
                cartItems.Remove(cartItem);
            }

        
           
            //if (!cartItems.Contains(cartItem))
            //{
            //    throw new ProductNotFoundException();
            //}
            //cartItems.Remove(cartItem);
           
          
        }


        /// <summary>
        /// Calcule et renvoie le prix total du panier.
        /// </summary>
        /// <returns>Prix total des produits du panier</returns>
        public double GetTotalPrice()
        {
            // Si le panier est vide, le total est égal à 0
            if (cartItems.Count == 0) return 0;

            // Calcul du total : prix du produit * quantité
            return cartItems.Sum(item => item.Product.Price*item.Quantity);
        }
    }
}
