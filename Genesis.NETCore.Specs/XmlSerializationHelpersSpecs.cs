using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Linq;
using System.Xml.Serialization;
using Genesis.NetCore.Entities.Enums;
using Genesis.NetCore.Entities.Requests.Initial;
using Genesis.NetCore.Entities.Responses.Error;
using Genesis.NetCore.Entities.Responses.Successful;
using Genesis.NetCore.Specs.Mocks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Genesis.NetCore.Specs
{
    [TestClass]
    public class describe_xml_serialization_helpers
    {
        // 8 threads x 5 rounds: 10/10 failing runs on unfixed code per stress spec
        private const int ConcurrentThreadCount = 8;
        private const int ConcurrentColdStartRounds = 5;

        private const string AeroitaliaAuthorize3dResponseXml =
            "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" +
            "<payment_response>" +
            "<transaction_type>authorize3d</transaction_type>" +
            "<status>pending_async</status>" +
            "<unique_id>3e5546ac2ef75b43d4b96b4fb617d52c</unique_id>" +
            "<transaction_id>b2026112701-tx</transaction_id>" +
            "<threeds_method_url>https://staging.gate.emerchantpay.net/threeds/threeds_method</threeds_method_url>" +
            "<threeds_method_continue_url>https://staging.gate.emerchantpay.net/threeds/threeds_method/3e5546ac2ef75b43d4b96b4fb617d52c</threeds_method_continue_url>" +
            "<mode>test</mode>" +
            "<timestamp>2026-11-26T13:26:41Z</timestamp>" +
            "<amount>100</amount>" +
            "<currency>EUR</currency>" +
            "<sent_to_acquirer>false</sent_to_acquirer>" +
            "</payment_response>";

        private const string AeroitaliaUniqueId = "3e5546ac2ef75b43d4b96b4fb617d52c";
        private const string AeroitaliaThreedsMethodUrl = "https://staging.gate.emerchantpay.net/threeds/threeds_method";
        private const string AeroitaliaThreedsMethodContinueUrl = "https://staging.gate.emerchantpay.net/threeds/threeds_method/3e5546ac2ef75b43d4b96b4fb617d52c";

        [TestInitialize]
        public void before_each()
        {
            SpecHelper.ResetXmlSerializationHelpersToColdState();
        }

        [TestMethod]
        public void it_should_parse_and_serialize_on_concurrent_cold_start()
        {
            var asyncMock = ResponseMocksFactory.CreateAuthorize3dAsyncSuccessResponse();
            var challengeMock = ResponseMocksFactory.Create3dV2ChallangeWith3dSecureSuccessResponse();

            for (var round = 0; round < ConcurrentColdStartRounds; round++)
            {
                var requests = CreateAuthorize3dRequests();
                var published = new XmlAttributeOverrides[ConcurrentThreadCount];

                SpecHelper.ResetXmlSerializationHelpersToColdState();

                SpecHelper.RunConcurrently(ConcurrentThreadCount, i =>
                {
                    asyncMock.Instance.should_be_parsable_from<CardTransactionSuccessResponse>(asyncMock.Xml);
                    challengeMock.Instance.should_be_parsable_from<CardTransactionSuccessResponse>(challengeMock.Xml);
                    requests[i].Instance.should_serialize_to(requests[i].Xml);

                    published[i] = GetPublishedOverrides();
                });

                should_have_published_one_complete_overrides_set(published);
            }
        }

        [TestMethod]
        public void it_should_execute_authorize3d_concurrently_after_cold_start()
        {
            var genesis = SpecHelper.CreateGenesisClient(mockHttpWebRequests: true);
            MockWebRequestCreate.SetResponseForNextMockHttpWebRequest(AeroitaliaAuthorize3dResponseXml);

            for (var round = 0; round < ConcurrentColdStartRounds; round++)
            {
                var requests = CreateAuthorize3dRequests();
                var published = new XmlAttributeOverrides[ConcurrentThreadCount];

                SpecHelper.ResetXmlSerializationHelpersToColdState();

                SpecHelper.RunConcurrently(ConcurrentThreadCount, i =>
                {
                    var result = genesis.Execute(requests[i].Instance);

                    result.should_be_success();
                    result.SuccessResponse.Status.should_be(TransactionStates.PendingAsync);
                    result.SuccessResponse.TransactionType.should_be(TransactionTypes.Authorize3d);
                    result.SuccessResponse.ThreedsMethodUrl.should_be(AeroitaliaThreedsMethodUrl);
                    result.SuccessResponse.ThreedsMethodContinueUrl.should_be(AeroitaliaThreedsMethodContinueUrl);
                    result.SuccessResponse.UniqueId.should_be(AeroitaliaUniqueId);

                    published[i] = GetPublishedOverrides();
                });

                should_have_published_one_complete_overrides_set(published);
            }
        }

        [TestMethod]
        public void it_should_not_publish_overrides_from_the_builder()
        {
            var built = (XmlAttributeOverrides)SpecHelper.InvokeXmlSerializationHelpersMethod("BuildXmlAttributeOverrides");

            Assert.IsNotNull(built);
            built.should_contain_every_interface_mapping();
            Assert.IsNull(GetPublishedOverrides());
            ((ICollection)SpecHelper.GetXmlSerializationHelpersField("serializers")).Count.should_be(0);
        }

        [TestMethod]
        public void it_should_reuse_one_serializer_per_type()
        {
            var first = GetSerializer(typeof(CardTransactionSuccessResponse));
            var second = GetSerializer(typeof(CardTransactionSuccessResponse));
            Assert.AreSame(first, second, "GetSerializer returned a new serializer for the same type");
            Assert.AreNotSame(first, GetSerializer(typeof(CardTransactionErrorResponse)));

            SpecHelper.ResetXmlSerializationHelpersToColdState();

            var collected = new ConcurrentBag<XmlSerializer>();
            SpecHelper.RunConcurrently(ConcurrentThreadCount, i =>
            {
                collected.Add(GetSerializer(typeof(CardTransactionSuccessResponse)));
            });

            var cached = ((IDictionary)SpecHelper.GetXmlSerializationHelpersField("serializers"))[typeof(CardTransactionSuccessResponse)];
            Assert.IsNotNull(cached);
            collected.Count.should_be(ConcurrentThreadCount);
            foreach (var serializer in collected)
            {
                Assert.AreSame(cached, serializer);
            }
        }

        [TestMethod]
        public void it_should_parse_and_serialize_existing_fixtures_after_cold_start()
        {
            var authorize3dSync = ResponseMocksFactory.CreateAuthorize3dSyncSuccessResponse();
            authorize3dSync.Instance.should_be_parsable_from<CardTransactionSuccessResponse>(authorize3dSync.Xml);
            var authorize3dAsync = ResponseMocksFactory.CreateAuthorize3dAsyncSuccessResponse();
            authorize3dAsync.Instance.should_be_parsable_from<CardTransactionSuccessResponse>(authorize3dAsync.Xml);
            var authorize3dError = ResponseMocksFactory.CreateAuthorize3dErrorResponse();
            authorize3dError.Instance.should_be_parsable_from<CardTransactionErrorResponse>(authorize3dError.Xml);
            var sale3dAsync = ResponseMocksFactory.CreateSale3dAsyncSuccessResponse();
            sale3dAsync.Instance.should_be_parsable_from<CardTransactionSuccessResponse>(sale3dAsync.Xml);
            var threedsV2Challenge = ResponseMocksFactory.Create3dV2ChallangeWith3dSecureSuccessResponse();
            threedsV2Challenge.Instance.should_be_parsable_from<CardTransactionSuccessResponse>(threedsV2Challenge.Xml);
            var threedsV2Fallback = ResponseMocksFactory.Create3dV2FallbackSuccessResponse();
            threedsV2Fallback.Instance.should_be_parsable_from<CardTransactionSuccessResponse>(threedsV2Fallback.Xml);
            var wpfCreateSuccess = ResponseMocksFactory.CreateWpfCreateSuccessResponse();
            wpfCreateSuccess.Instance.should_be_parsable_from<WpfCreateSuccessResponse>(wpfCreateSuccess.Xml);
            var wpfCreateError = ResponseMocksFactory.CreateWpfCreateErrorResponse();
            wpfCreateError.Instance.should_be_parsable_from<WpfCreateErrorResponse>(wpfCreateError.Xml);

            var authorize3dRequest = RequestMocksFactory.CreateValidAuthorize3dAsync();
            authorize3dRequest.Instance.should_serialize_to(authorize3dRequest.Xml);
            var sale3dRequest = RequestMocksFactory.CreateValidSale3dSync();
            sale3dRequest.Instance.should_serialize_to(sale3dRequest.Xml);
            var wpfCreateRequest = RequestMocksFactory.CreateValidWpfCreate();
            wpfCreateRequest.Instance.should_serialize_to(wpfCreateRequest.Xml);
            var captureRequest = RequestMocksFactory.CreateValidCapture();
            captureRequest.Instance.should_serialize_to(captureRequest.Xml);
        }

        [TestMethod]
        public void it_should_publish_complete_overrides()
        {
            AeroitaliaAuthorize3dResponseXml.should_parse_to_success_response<CardTransactionSuccessResponse, CardTransactionErrorResponse>();
            AeroitaliaAuthorize3dResponseXml.should_parse_to_response<CardTransactionSuccessResponse, CardTransactionErrorResponse>(result =>
            {
                result.SuccessResponse.Status.should_be(TransactionStates.PendingAsync);
                result.SuccessResponse.TransactionType.should_be(TransactionTypes.Authorize3d);
                result.SuccessResponse.UniqueId.should_be(AeroitaliaUniqueId);
                result.SuccessResponse.ThreedsMethodUrl.should_be(AeroitaliaThreedsMethodUrl);
                result.SuccessResponse.ThreedsMethodContinueUrl.should_be(AeroitaliaThreedsMethodContinueUrl);
            });

            var published = GetPublishedOverrides();
            Assert.IsNotNull(published);
            published.should_contain_every_interface_mapping();
        }

        private static EntityMock<Authorize3d>[] CreateAuthorize3dRequests()
        {
            return Enumerable.Range(0, ConcurrentThreadCount)
                .Select(i => RequestMocksFactory.CreateValidAuthorize3dAsync())
                .ToArray();
        }

        private static XmlAttributeOverrides GetPublishedOverrides()
        {
            return (XmlAttributeOverrides)SpecHelper.GetXmlSerializationHelpersField("xmlAttributeOverrides");
        }

        private static XmlSerializer GetSerializer(Type type)
        {
            return (XmlSerializer)SpecHelper.InvokeXmlSerializationHelpersMethod("GetSerializer", type);
        }

        private static void should_have_published_one_complete_overrides_set(XmlAttributeOverrides[] published)
        {
            Assert.IsNotNull(published[0], "Thread 0 saw no published overrides");
            for (var i = 0; i < published.Length; i++)
            {
                Assert.AreSame(published[0], published[i],
                    string.Format("Thread {0} saw a different published overrides instance than thread 0", i));
            }

            GetPublishedOverrides().should_contain_every_interface_mapping();
        }
    }
}
