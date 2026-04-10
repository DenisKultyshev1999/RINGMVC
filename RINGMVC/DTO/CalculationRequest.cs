namespace RINGMVC.DTO;

public class CalculationRequest
{
    public decimal Di { get; set; }        //наружный диаметр
    public decimal d { get; set; }         //внутренний диаметр 
    public decimal H { get; set; }         //высота
    public decimal x { get; set; }         //Кол-во деталей 
    public decimal y { get; set; }         //Длина реза
    public decimal z { get; set; }         //Кол-во резов 
    public decimal Q { get; set; }         //напуск на пробу
    public decimal NapuskTO { get; set; }  //напуск на термообработку
}