import type { Collection } from '@collexa/common';

export default function Home() {
  const exampleCollection: Collection = {
    id: '1',
    name: 'My First Collection',
    description: 'This is a sample collection.',
    userId: 'user1',
    fields: [
      { id: 'f1', name: 'Title', type: 'text', required: true },
      { id: 'f2', name: 'Year', type: 'number', required: false },
    ],
  };

  return (
    <main className="flex min-h-screen flex-col items-center justify-center p-24">
      <div className="z-10 w-full max-w-5xl items-center justify-between font-mono text-sm lg:flex">
        <h1 className="text-4xl font-bold">Collexa Web</h1>
        <p>A new way to manage your collections.</p>
        <div className="mt-8 rounded-lg border border-gray-700 bg-gray-800 p-4">
          <h2 className="text-2xl font-semibold">{exampleCollection.name}</h2>
          <p>{exampleCollection.description}</p>
        </div>
      </div>
    </main>
  );
}
