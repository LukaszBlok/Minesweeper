using Raven.Client.Documents;

namespace Server
{
    public class DocumentStoreHolder
    {
        // https://demo.ravendb.net/demos/csharp/basics/the-document-store
        private static readonly Lazy<IDocumentStore> _store = new Lazy<IDocumentStore>(CreateDocumentStore);

        private static IDocumentStore CreateDocumentStore()
        {
            string serverURL = "http://localhost:8080";
            string databaseName = "Game";

            IDocumentStore documentStore = new DocumentStore
            {
                Urls = new[] { serverURL },
                Database = databaseName
            };

            documentStore.Initialize();
            return documentStore;
        }

        public static IDocumentStore Store
        {
            get { return _store.Value; }
        }
    }
}
