import { StatusBar } from 'expo-status-bar';
import { StyleSheet, Text, View, SafeAreaView } from 'react-native';
import { Collection } from '@collexa/common';

export default function App() {
  const exampleCollection: Collection = {
    id: '1',
    name: 'My Mobile Collection',
    description: 'This is a sample collection from mobile.',
    userId: 'user1',
    fields: [
      { id: 'f1', name: 'Title', type: 'text', required: true },
      { id: 'f2', name: 'Year', type: 'number', required: false },
    ],
  };

  return (
    <SafeAreaView style={styles.container}>
      <View style={styles.header}>
        <Text style={styles.title}>Collexa Mobile</Text>
      </View>
      <View style={styles.card}>
        <Text style={styles.cardTitle}>{exampleCollection.name}</Text>
        <Text style={styles.cardDescription}>{exampleCollection.description}</Text>
      </View>
      <StatusBar style="auto" />
    </SafeAreaView>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#f0f2f5',
  },
  header: {
    padding: 20,
    backgroundColor: '#fff',
    borderBottomWidth: 1,
    borderBottomColor: '#ddd',
  },
  title: {
    fontSize: 24,
    fontWeight: 'bold',
    textAlign: 'center',
  },
  card: {
    margin: 20,
    padding: 20,
    borderRadius: 8,
    backgroundColor: '#fff',
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 2 },
    shadowOpacity: 0.1,
    shadowRadius: 4,
    elevation: 3,
  },
  cardTitle: {
    fontSize: 18,
    fontWeight: 'bold',
    marginBottom: 8,
  },
  cardDescription: {
    fontSize: 14,
    color: '#666',
  },
});
