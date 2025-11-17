export interface Collection {
  id: string;
  name: string;
  description: string;
  imageUrl?: string;
  fields: Field[];
  userId: string;
}

export interface Item {
  id: string;
  collectionId: string;
  values: { [key: string]: any };
}

export type FieldType = 'text' | 'number' | 'date' | 'image';

export interface Field {
  id: string;
  name: string;
  type: FieldType;
  required: boolean;
}
