namespace Projet_UAA6_Exam.BusinessExceptions
{
    public class ProductNotFoundException : Exception
    {
        public ProductNotFoundException() : base("Le produit n'est pas dans le panier") { }
    }
}
