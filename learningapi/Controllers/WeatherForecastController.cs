using learningapi.Models;
using learningapi.Models_DTO_;
using learningapi.Services;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace learningapi.Controllers;

[ApiController]
[Route("test")]
public class TestController : ControllerBase
{
    private readonly ICar car;
    private readonly Car_service ser;
    private readonly Car_Colour colour1;
    private readonly CarInventory inventory1;
    private readonly Phone_Service Service;
    private readonly Adding Adding1;
    private readonly Put put1;
    private readonly Search Search1;
    private readonly Post_new Post_new1;
    private readonly Order order1;
    private readonly Get_All Getall1;
    public TestController(ICar car, Car_service ser, Car_Colour colour1, CarInventory inventory1, Phone_Service Service, Adding Adding1, Put Put1, Search Search1, Post_new Post_new1, Order order1,Get_All Getall1)
    {
        this.car = car;
        this.ser = ser;
        this.colour1 = colour1;
        this.inventory1 = inventory1;
        this.Service = Service;
        this.Adding1 = Adding1;
        this.put1 = Put1;
        this.Search1 = Search1;
        this.Post_new1 = Post_new1;
        this.order1 = order1;
        this.Getall1 = Getall1;
    }

    [HttpGet("start")]
    public IActionResult Start()
    {
        return Ok(car.Start());
    }

    [HttpPost("create")]
    public IActionResult CreateCar(CreateCarRequest request)
    {
        return Ok($"Brand: {request.Brand}, Year: {request.Year}");
    }
    [HttpGet("car/{id}")]
    public IActionResult Get(int id)
    {
        var result = ser.Getbyid(id);
        return Ok(result);
    }
    [HttpGet("car")]
    public IActionResult Getbycolourandyear([FromQuery] int? year, [FromQuery] string colour)
    {
        var result = colour1.Getbycar(year, colour);
        return Ok(result);
    }
    [HttpDelete("delete/{id}")]
    private IActionResult Delbyid(int id)
    {
        return Ok($"Car with ID {id} has been deleted.");

    }
    [HttpGet("Cars")]
    public IActionResult GetAllCars(int id, string Name, string Colour)
    {
        var cars = ser.GetAllCars(id, Colour, Name);
        return Ok(cars);
    }
    [HttpGet("inventory")]
    public IActionResult Get_Inventory()
    {
        var cars = inventory1.Get_Inventory();
        return Ok(cars);

    }
    [HttpGet("AD")]
    public IActionResult Get_AD()
    {
        var cars_AD = inventory1.Get_AD();
        return Ok(cars_AD);
    }
    [HttpGet("phones")]
    public IActionResult Get_PhoneAd()
    {
        var ad = Service.Get_PhoneAd();
        return Ok(ad);
    }
    [HttpDelete("Delete/{id}")]
    public IActionResult DeleteById(int id)

    {
        var updated_list = Service.DeleteById(id);
        return Ok(updated_list);

    }
    [HttpPost("Add")]
    public IActionResult Add_new([FromBody] Request Updated_Data)
    {
        var Replace_id = Adding1.Add_new(Updated_Data);
        return Ok(Replace_id);
    }
    [HttpPut("Replace/{id}")]
    public IActionResult Update([FromRoute] int id, [FromBody] New Replace_Data)
    {
        var Update_Ph = put1.Update(id, Replace_Data);
        return Ok(Update_Ph);
    }
    [HttpGet("Search")]
    public IActionResult Search_Price(int Price)
    {
        var result = Search1.Search_Price(Price);
        return Ok(result);
    }
    [HttpPost("Add_new")]
    public IActionResult Add_New([FromBody] New_Request New_Data)
    {
        var New = Post_new1.Add_New(New_Data);
        return Ok(New);

    }
    [HttpGet("order")]
    public IActionResult OrderBy(string name)
    {
        var ord = order1.OrderBy(name);
        return Ok(ord);
    }
    [HttpGet("getbyprice&colour")]
    public async Task<IActionResult> Phonebypc([FromQuery] string name, int price)
    {
        var phones = await Post_new1.Phonebypc(name, price);
        return Ok(phones);
    }
    [HttpGet("loss")]
    public async Task<IActionResult> Loss_ones()
    {
        var loss = await Post_new1.Loss_ones();
        return Ok(loss);
    }
    [HttpGet("offer")]
    public async Task<IActionResult> Get_Samsung(string name)
    {
        var get = await Post_new1.Get_Samsung(name);
        return Ok(get);
    }
    [HttpPost("inflation")]
    public async Task<IActionResult> Add_New_Price(int Price)
    {
        var Phones = Post_new1.Add_New_Price(Price);
        return Ok(Phones);
    }
    [HttpPut("Tax")]
    public async Task<IActionResult> Updated_Price([FromQuery] int Price, [FromQuery] string name, [FromQuery] string? Colour)
    {
        var Updated_Phones = Post_new1.Updated_Price(Price, name, Colour);
        return Ok(Updated_Phones);
    }
    [HttpPost("New_Phones")]
    public async Task<IActionResult> New_Phones(New_Request Request)
    {
        var New_Phones = Post_new1.New_Phones(Request);
        return Ok(New_Phones);
    }
    [HttpPost("Trade")]
    public async Task<IActionResult> Tradein(Trade trade)
    {
        var Trade = Post_new1.Tradein(trade);
        return Ok(Trade);
    }
    [HttpPatch("Price_Change")]
    public async Task<IActionResult> Change_Price(int Id,int Price)
    {
        var New_Phones = Post_new1.Change_Price(Id,Price);
        return Ok(New_Phones);


    }
    [HttpDelete("Deleting")]
    public async Task<IActionResult> Delete_Id(Delete_Id del)
    {
        var rem = Post_new1.Delete_Id(del);
        return Ok(rem);
    }
    [HttpPost("AddPhone")]
    public async Task<IActionResult> Add(New_Request Request)
    {
        var result = await Post_new1.Add(Request);
        return Ok(result);
    }
    [HttpPost("Inventory")]
    public async Task<IActionResult> SyncInventory(List<New_Request> Request)
    {
        var sync=Post_new1.SyncInventory(Request);
        return Ok(sync);    
    }
    [HttpGet("All")]
    public async Task<IActionResult> Get_All()
    {
        var all = Getall1.All_Things();
        return Ok(all);
    }

}