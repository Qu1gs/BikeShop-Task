export interface Bike {
  ref: string;
  manufacturer: string;
  model: string;
  category: string;
  price: string;
  colour: string;
  weight: string;
  imgUrl?: string;
  inFavourites?: boolean;
}

export interface CreateBikeRequest {
  manufacturer: string;
  model: string;
  category: string;
  price: number;
  colour: string;
  weightKg: number;
  imgUrl: string;
}
