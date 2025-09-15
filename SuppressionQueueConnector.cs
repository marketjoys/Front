using System;
using Microsoft.ServiceBus.Messaging;
using Microsoft.ServiceBus;
using System.Web.Configuration;
using System.Configuration;

namespace InfoJoy.WebUI
{
    public static class SuppressionQueueConnector
    {

        // Thread-safe. Recommended that you cache rather than recreating it
        // on every request.
        public static QueueClient QueueClient;



        public static NamespaceManager CreateNamespaceManager()
        {

            var Namespace = WebConfigurationManager.AppSettings["Namespace"];
            //var QueueName = ConfigurationManager.AppSettings["QueueName"];
            var QueueName = ConfigurationManager.AppSettings["SuppressionQueueName"];
            var RootManageSharedAccessKey = WebConfigurationManager.AppSettings["RootManageSharedAccessKey"];
            // Create the namespace manager which gives you access to
            // management operations.
            var uri = ServiceBusEnvironment.CreateServiceUri(
                "sb", Namespace, String.Empty);
            var tP = TokenProvider.CreateSharedAccessSignatureTokenProvider(
                "RootManageSharedAccessKey", RootManageSharedAccessKey);
            return new NamespaceManager(uri, tP);
        }

        public static void Initialize()
        {
            // Using Http to be friendly with outbound firewalls.
            ServiceBusEnvironment.SystemConnectivity.Mode =
                ConnectivityMode.Http;

            // Create the namespace manager which gives you access to
            // management operations.
            var namespaceManager = CreateNamespaceManager();
            var Namespace = WebConfigurationManager.AppSettings["Namespace"];
            var QueueName = ConfigurationManager.AppSettings["SuppressionQueueName"];
            // Create the queue if it does not exist already.
            if (!namespaceManager.QueueExists(QueueName))
            {
                namespaceManager.CreateQueue(QueueName);
            }

            // Get a client to the queue.
            var messagingFactory = MessagingFactory.Create(
                namespaceManager.Address,
                namespaceManager.Settings.TokenProvider);
            QueueClient = messagingFactory.CreateQueueClient(
                QueueName);

        }
    }

}