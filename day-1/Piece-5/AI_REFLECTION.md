# AI Reflection

## Claude Code — Strategy Pattern

I refractored the discount calculation for the ordersItems using the Strategy Design Pattern. It added IDiscountStrategy interface with a class for each discounted strategy. One thing good I saw was that all were wired less and they were loosely coupled.

However, their are few things which are still not clear for me as I don't know some C# syntaxes. But I know the workflow and working of the design pattern. By doing ```git diff```, I checked whether original business logic is hampered or not. This strategy follows the open/close principle and in future if we need to add more discount strategies, those can be added without modifying the actual interface.

## GitHub Copilot — Test Generation

I generated the two test cases for discount validation using the copilot which include spaced discount code and invalid discount code. It saved my time of generating the test cases based on newly added Strategy design pattern.

But copilot should log the sample data which is provided to test so that we get an idea about which inputs are given to the test cases and how these cases behave on these input.
## My Takeaway

According to me, both are good but sometimes the code becomes so messy that its not readable. So required output should be first reviwed and then accepted. Claude was most useful for coding design patterns, while Copilot was useful for generating tests for those design pattern.

At 2.00 am, for solving an production issue, I will use claude as its good for coding tasks but all the code would be reviwed by me first then shipped to the pipeline.

The biggest lesson from this session was that AI-generated code is a starting point, not a substitute for engineering judgment but it keeps the power to break the system.