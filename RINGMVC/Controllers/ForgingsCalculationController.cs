using Microsoft.AspNetCore.Mvc;
using RINGMVC.DTO;
using RINGMVC.Services;
using System.Text.Json;  

namespace RINGMVC.Controllers;

public class ForgingsCalculationController : Controller
{
    private readonly ForgingCalculator _calculator;

    public ForgingsCalculationController(ForgingCalculator calculator)
    {
        _calculator = calculator;
    }


    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Calculate(CalculationRequest request)
    {
        if (request == null ||
            request.Di <= 0 || request.d <= 0 || request.H <= 0 || request.x <= 0)
        {
            TempData["Error"] = "Проверьте введённые данные. Все основные размеры должны быть больше 0.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            var result = _calculator.Calculate(request);


            TempData["CalculationResult"] = JsonSerializer.Serialize(result);

            return RedirectToAction(nameof(Result));
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Ошибка расчёта: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    public IActionResult Result()
    {
        if (TempData["CalculationResult"] is not string json)
        {
            TempData["Error"] = "Результат расчёта не найден. Выполните расчёт заново.";
            return RedirectToAction(nameof(Index));
        }
        var result = JsonSerializer.Deserialize<CalculationResult>(json);
        return View(result);
    }
}