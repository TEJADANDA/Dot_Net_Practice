using FluentValidation;
using learningapi.Models_DTO_;

namespace learningapi.Services
{
    public class Validator : AbstractValidator<Delete_Id>
    {
        public Validator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("must be greater than 0");
        
        }
    }
    public class validtor1 : AbstractValidator<New_Request>
    {
        public validtor1()
        {
            RuleFor(x => x.Model_name).NotEmpty().WithMessage("enter some name");
            RuleFor(x => x.Colour).NotEmpty().WithMessage("enter some name");
            RuleFor(x => x.Sales_price).GreaterThan(0).WithMessage("Must be +ve");
            RuleFor(x => x.Purchase_price).GreaterThan(0).WithMessage("must be +ve");

        }
    }

  

    
}
