import { OrderDetails } from "./order-details";

export class Order {
    constructor(
        public CustomerName:string,
        public TotalPayment:number,
        public customerEmail: string,
        public OrderDetails:OrderDetails[]
    ){}

}
