export class Products {
    constructor(
    public productId: number,
    public productName: string,
    public categoryName: string ,
    public companyName:string ,
    public description :string ,
    public price:number ,
    public imageUrl :string ,
    public lastUpdate : Date
  ) {}
}
