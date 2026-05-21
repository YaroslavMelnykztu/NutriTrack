using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NutriTrack.Models;

public class FoodLog
{
    [Key]
    public int Id { get; set; }

    [Required]
    public DateTime ConsumptionDate { get; set; }

    public double ServingSizeGrams { get; set; }

    public int UserId { get; set; }

    [ForeignKey("UserId")]
    public virtual User User { get; set; }

    public int ProductId { get; set; }

    [ForeignKey("ProductId")]
    public virtual Product Product { get; set; }

    [NotMapped]
    public const double StandardPortionSize = 100.0;

    private double CalculateNutrientTotal(double? nutrientValuePer100g)
    {
        if (nutrientValuePer100g == null)
        {
            return 0;
        }

        return (nutrientValuePer100g.Value * ServingSizeGrams) / StandardPortionSize;
    }

    [NotMapped]
    public double TotalCalories => CalculateNutrientTotal(Product?.Calories);

    [NotMapped]
    public double TotalProteins => CalculateNutrientTotal(Product?.Proteins);

    [NotMapped]
    public double TotalFats => CalculateNutrientTotal(Product?.Fats);

    [NotMapped]
    public double TotalCarbs => CalculateNutrientTotal(Product?.Carbohydrates);
}