using System;
using System.Runtime.InteropServices;

namespace Evergine.Bindings.Vulkan
{
	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBaseOutStructure
	{
		public VkStructureType sType;
		public VkBaseOutStructure* pNext;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBaseInStructure
	{
		public VkStructureType sType;
		public VkBaseInStructure* pNext;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkOffset2D
	{
		public int x;
		public int y;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkOffset3D
	{
		public int x;
		public int y;
		public int z;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExtent2D
	{
		public uint width;
		public uint height;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExtent3D
	{
		public uint width;
		public uint height;
		public uint depth;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkViewport
	{
		public float x;
		public float y;
		public float width;
		public float height;
		public float minDepth;
		public float maxDepth;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRect2D
	{
		public VkOffset2D offset;
		public VkExtent2D extent;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkClearRect
	{
		public VkRect2D rect;
		public uint baseArrayLayer;
		public uint layerCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkComponentMapping
	{
		public VkComponentSwizzle r;
		public VkComponentSwizzle g;
		public VkComponentSwizzle b;
		public VkComponentSwizzle a;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceProperties
	{
		public uint apiVersion;
		public uint driverVersion;
		public uint vendorID;
		public uint deviceID;
		public VkPhysicalDeviceType deviceType;
		public fixed byte deviceName[(int)VulkanNative.VK_MAX_PHYSICAL_DEVICE_NAME_SIZE];
		public fixed byte pipelineCacheUUID[(int)VulkanNative.VK_UUID_SIZE];
		public VkPhysicalDeviceLimits limits;
		public VkPhysicalDeviceSparseProperties sparseProperties;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExtensionProperties
	{
		public fixed byte extensionName[(int)VulkanNative.VK_MAX_EXTENSION_NAME_SIZE];
		public uint specVersion;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkLayerProperties
	{
		public fixed byte layerName[(int)VulkanNative.VK_MAX_EXTENSION_NAME_SIZE];
		public uint specVersion;
		public uint implementationVersion;
		public fixed byte description[(int)VulkanNative.VK_MAX_DESCRIPTION_SIZE];
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkApplicationInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public byte* pApplicationName;
		public uint applicationVersion;
		public byte* pEngineName;
		public uint engineVersion;
		public uint apiVersion;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAllocationCallbacks
	{
		public void* pUserData;
		public IntPtr pfnAllocation;
		public IntPtr pfnReallocation;
		public IntPtr pfnFree;
		public IntPtr pfnInternalAllocation;
		public IntPtr pfnInternalFree;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceQueueCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceQueueCreateFlags flags;
		public uint queueFamilyIndex;
		public uint queueCount;
		public float* pQueuePriorities;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public uint queueCreateInfoCount;
		public VkDeviceQueueCreateInfo* pQueueCreateInfos;
		public uint enabledLayerCount;
		public byte** ppEnabledLayerNames;
		public uint enabledExtensionCount;
		public byte** ppEnabledExtensionNames;
		public VkPhysicalDeviceFeatures* pEnabledFeatures;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkInstanceCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkInstanceCreateFlags flags;
		public VkApplicationInfo* pApplicationInfo;
		public uint enabledLayerCount;
		public byte** ppEnabledLayerNames;
		public uint enabledExtensionCount;
		public byte** ppEnabledExtensionNames;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkQueueFamilyProperties
	{
		public VkQueueFlags queueFlags;
		public uint queueCount;
		public uint timestampValidBits;
		public VkExtent3D minImageTransferGranularity;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMemoryProperties
	{
		public uint memoryTypeCount;
		public VkMemoryType memoryTypes_0;
		public VkMemoryType memoryTypes_1;
		public VkMemoryType memoryTypes_2;
		public VkMemoryType memoryTypes_3;
		public VkMemoryType memoryTypes_4;
		public VkMemoryType memoryTypes_5;
		public VkMemoryType memoryTypes_6;
		public VkMemoryType memoryTypes_7;
		public VkMemoryType memoryTypes_8;
		public VkMemoryType memoryTypes_9;
		public VkMemoryType memoryTypes_10;
		public VkMemoryType memoryTypes_11;
		public VkMemoryType memoryTypes_12;
		public VkMemoryType memoryTypes_13;
		public VkMemoryType memoryTypes_14;
		public VkMemoryType memoryTypes_15;
		public VkMemoryType memoryTypes_16;
		public VkMemoryType memoryTypes_17;
		public VkMemoryType memoryTypes_18;
		public VkMemoryType memoryTypes_19;
		public VkMemoryType memoryTypes_20;
		public VkMemoryType memoryTypes_21;
		public VkMemoryType memoryTypes_22;
		public VkMemoryType memoryTypes_23;
		public VkMemoryType memoryTypes_24;
		public VkMemoryType memoryTypes_25;
		public VkMemoryType memoryTypes_26;
		public VkMemoryType memoryTypes_27;
		public VkMemoryType memoryTypes_28;
		public VkMemoryType memoryTypes_29;
		public VkMemoryType memoryTypes_30;
		public VkMemoryType memoryTypes_31;
		public uint memoryHeapCount;
		public VkMemoryHeap memoryHeaps_0;
		public VkMemoryHeap memoryHeaps_1;
		public VkMemoryHeap memoryHeaps_2;
		public VkMemoryHeap memoryHeaps_3;
		public VkMemoryHeap memoryHeaps_4;
		public VkMemoryHeap memoryHeaps_5;
		public VkMemoryHeap memoryHeaps_6;
		public VkMemoryHeap memoryHeaps_7;
		public VkMemoryHeap memoryHeaps_8;
		public VkMemoryHeap memoryHeaps_9;
		public VkMemoryHeap memoryHeaps_10;
		public VkMemoryHeap memoryHeaps_11;
		public VkMemoryHeap memoryHeaps_12;
		public VkMemoryHeap memoryHeaps_13;
		public VkMemoryHeap memoryHeaps_14;
		public VkMemoryHeap memoryHeaps_15;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryAllocateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong allocationSize;
		public uint memoryTypeIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryRequirements
	{
		public ulong size;
		public ulong alignment;
		public uint memoryTypeBits;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSparseImageFormatProperties
	{
		public VkImageAspectFlags aspectMask;
		public VkExtent3D imageGranularity;
		public VkSparseImageFormatFlags flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSparseImageMemoryRequirements
	{
		public VkSparseImageFormatProperties formatProperties;
		public uint imageMipTailFirstLod;
		public ulong imageMipTailSize;
		public ulong imageMipTailOffset;
		public ulong imageMipTailStride;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryType
	{
		public VkMemoryPropertyFlags propertyFlags;
		public uint heapIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryHeap
	{
		public ulong size;
		public VkMemoryHeapFlags flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMappedMemoryRange
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceMemory memory;
		public ulong offset;
		public ulong size;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkFormatProperties
	{
		public VkFormatFeatureFlags linearTilingFeatures;
		public VkFormatFeatureFlags optimalTilingFeatures;
		public VkFormatFeatureFlags bufferFeatures;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageFormatProperties
	{
		public VkExtent3D maxExtent;
		public uint maxMipLevels;
		public uint maxArrayLayers;
		public VkSampleCountFlags sampleCounts;
		public ulong maxResourceSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorBufferInfo
	{
		public VkBuffer buffer;
		public ulong offset;
		public ulong range;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorImageInfo
	{
		public VkSampler sampler;
		public VkImageView imageView;
		public VkImageLayout imageLayout;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkWriteDescriptorSet
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDescriptorSet dstSet;
		public uint dstBinding;
		public uint dstArrayElement;
		public uint descriptorCount;
		public VkDescriptorType descriptorType;
		public VkDescriptorImageInfo* pImageInfo;
		public VkDescriptorBufferInfo* pBufferInfo;
		public VkBufferView* pTexelBufferView;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCopyDescriptorSet
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDescriptorSet srcSet;
		public uint srcBinding;
		public uint srcArrayElement;
		public VkDescriptorSet dstSet;
		public uint dstBinding;
		public uint dstArrayElement;
		public uint descriptorCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBufferUsageFlags2CreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong usage;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBufferCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBufferCreateFlags flags;
		public ulong size;
		public VkBufferUsageFlags usage;
		public VkSharingMode sharingMode;
		public uint queueFamilyIndexCount;
		public uint* pQueueFamilyIndices;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBufferViewCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public VkBuffer buffer;
		public VkFormat format;
		public ulong offset;
		public ulong range;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageSubresource
	{
		public VkImageAspectFlags aspectMask;
		public uint mipLevel;
		public uint arrayLayer;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageSubresourceLayers
	{
		public VkImageAspectFlags aspectMask;
		public uint mipLevel;
		public uint baseArrayLayer;
		public uint layerCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageSubresourceRange
	{
		public VkImageAspectFlags aspectMask;
		public uint baseMipLevel;
		public uint levelCount;
		public uint baseArrayLayer;
		public uint layerCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryBarrier
	{
		public VkStructureType sType;
		public void* pNext;
		public VkAccessFlags srcAccessMask;
		public VkAccessFlags dstAccessMask;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBufferMemoryBarrier
	{
		public VkStructureType sType;
		public void* pNext;
		public VkAccessFlags srcAccessMask;
		public VkAccessFlags dstAccessMask;
		public uint srcQueueFamilyIndex;
		public uint dstQueueFamilyIndex;
		public VkBuffer buffer;
		public ulong offset;
		public ulong size;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageMemoryBarrier
	{
		public VkStructureType sType;
		public void* pNext;
		public VkAccessFlags srcAccessMask;
		public VkAccessFlags dstAccessMask;
		public VkImageLayout oldLayout;
		public VkImageLayout newLayout;
		public uint srcQueueFamilyIndex;
		public uint dstQueueFamilyIndex;
		public VkImage image;
		public VkImageSubresourceRange subresourceRange;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageCreateFlags flags;
		public VkImageType imageType;
		public VkFormat format;
		public VkExtent3D extent;
		public uint mipLevels;
		public uint arrayLayers;
		public VkSampleCountFlags samples;
		public VkImageTiling tiling;
		public VkImageUsageFlags usage;
		public VkSharingMode sharingMode;
		public uint queueFamilyIndexCount;
		public uint* pQueueFamilyIndices;
		public VkImageLayout initialLayout;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageCreateFlags2CreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageUsageFlags2CreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong usage;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSubresourceLayout
	{
		public ulong offset;
		public ulong size;
		public ulong rowPitch;
		public ulong arrayPitch;
		public ulong depthPitch;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageViewCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageViewCreateFlags flags;
		public VkImage image;
		public VkImageViewType viewType;
		public VkFormat format;
		public VkComponentMapping components;
		public VkImageSubresourceRange subresourceRange;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBufferCopy
	{
		public ulong srcOffset;
		public ulong dstOffset;
		public ulong size;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSparseMemoryBind
	{
		public ulong resourceOffset;
		public ulong size;
		public VkDeviceMemory memory;
		public ulong memoryOffset;
		public VkSparseMemoryBindFlags flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSparseImageMemoryBind
	{
		public VkImageSubresource subresource;
		public VkOffset3D offset;
		public VkExtent3D extent;
		public VkDeviceMemory memory;
		public ulong memoryOffset;
		public VkSparseMemoryBindFlags flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSparseBufferMemoryBindInfo
	{
		public VkBuffer buffer;
		public uint bindCount;
		public VkSparseMemoryBind* pBinds;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSparseImageOpaqueMemoryBindInfo
	{
		public VkImage image;
		public uint bindCount;
		public VkSparseMemoryBind* pBinds;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSparseImageMemoryBindInfo
	{
		public VkImage image;
		public uint bindCount;
		public VkSparseImageMemoryBind* pBinds;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBindSparseInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint waitSemaphoreCount;
		public VkSemaphore* pWaitSemaphores;
		public uint bufferBindCount;
		public VkSparseBufferMemoryBindInfo* pBufferBinds;
		public uint imageOpaqueBindCount;
		public VkSparseImageOpaqueMemoryBindInfo* pImageOpaqueBinds;
		public uint imageBindCount;
		public VkSparseImageMemoryBindInfo* pImageBinds;
		public uint signalSemaphoreCount;
		public VkSemaphore* pSignalSemaphores;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageCopy
	{
		public VkImageSubresourceLayers srcSubresource;
		public VkOffset3D srcOffset;
		public VkImageSubresourceLayers dstSubresource;
		public VkOffset3D dstOffset;
		public VkExtent3D extent;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageBlit
	{
		public VkImageSubresourceLayers srcSubresource;
		public VkOffset3D srcOffsets_0;
		public VkOffset3D srcOffsets_1;
		public VkImageSubresourceLayers dstSubresource;
		public VkOffset3D dstOffsets_0;
		public VkOffset3D dstOffsets_1;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBufferImageCopy
	{
		public ulong bufferOffset;
		public uint bufferRowLength;
		public uint bufferImageHeight;
		public VkImageSubresourceLayers imageSubresource;
		public VkOffset3D imageOffset;
		public VkExtent3D imageExtent;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkStridedDeviceAddressRangeKHR
	{
		public ulong address;
		public ulong size;
		public ulong stride;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCopyMemoryIndirectCommandKHR
	{
		public ulong srcAddress;
		public ulong dstAddress;
		public ulong size;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCopyMemoryIndirectInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkAddressCopyFlagsKHR srcCopyFlags;
		public VkAddressCopyFlagsKHR dstCopyFlags;
		public uint copyCount;
		public VkStridedDeviceAddressRangeKHR copyAddressRange;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCopyMemoryToImageIndirectCommandKHR
	{
		public ulong srcAddress;
		public uint bufferRowLength;
		public uint bufferImageHeight;
		public VkImageSubresourceLayers imageSubresource;
		public VkOffset3D imageOffset;
		public VkExtent3D imageExtent;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCopyMemoryToImageIndirectInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkAddressCopyFlagsKHR srcCopyFlags;
		public uint copyCount;
		public VkStridedDeviceAddressRangeKHR copyAddressRange;
		public VkImage dstImage;
		public VkImageLayout dstImageLayout;
		public VkImageSubresourceLayers* pImageSubresources;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageResolve
	{
		public VkImageSubresourceLayers srcSubresource;
		public VkOffset3D srcOffset;
		public VkImageSubresourceLayers dstSubresource;
		public VkOffset3D dstOffset;
		public VkExtent3D extent;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkShaderModuleCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public UIntPtr codeSize;
		public uint* pCode;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorSetLayoutBinding
	{
		public uint binding;
		public VkDescriptorType descriptorType;
		public uint descriptorCount;
		public VkShaderStageFlags stageFlags;
		public VkSampler* pImmutableSamplers;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorSetLayoutCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDescriptorSetLayoutCreateFlags flags;
		public uint bindingCount;
		public VkDescriptorSetLayoutBinding* pBindings;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorPoolSize
	{
		public VkDescriptorType type;
		public uint descriptorCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorPoolCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDescriptorPoolCreateFlags flags;
		public uint maxSets;
		public uint poolSizeCount;
		public VkDescriptorPoolSize* pPoolSizes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorSetAllocateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDescriptorPool descriptorPool;
		public uint descriptorSetCount;
		public VkDescriptorSetLayout* pSetLayouts;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSpecializationMapEntry
	{
		public uint constantID;
		public uint offset;
		public UIntPtr size;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSpecializationInfo
	{
		public uint mapEntryCount;
		public VkSpecializationMapEntry* pMapEntries;
		public UIntPtr dataSize;
		public void* pData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineShaderStageCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipelineShaderStageCreateFlags flags;
		public VkShaderStageFlags stage;
		public VkShaderModule module;
		public byte* pName;
		public VkSpecializationInfo* pSpecializationInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkComputePipelineCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipelineCreateFlags flags;
		public VkPipelineShaderStageCreateInfo stage;
		public VkPipelineLayout layout;
		public VkPipeline basePipelineHandle;
		public int basePipelineIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkComputePipelineIndirectBufferInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong deviceAddress;
		public ulong size;
		public ulong pipelineDeviceAddressCaptureReplay;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineCreateFlags2CreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVertexInputBindingDescription
	{
		public uint binding;
		public uint stride;
		public VkVertexInputRate inputRate;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVertexInputAttributeDescription
	{
		public uint location;
		public uint binding;
		public VkFormat format;
		public uint offset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineVertexInputStateCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public uint vertexBindingDescriptionCount;
		public VkVertexInputBindingDescription* pVertexBindingDescriptions;
		public uint vertexAttributeDescriptionCount;
		public VkVertexInputAttributeDescription* pVertexAttributeDescriptions;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineInputAssemblyStateCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public VkPrimitiveTopology topology;
		public VkBool32 primitiveRestartEnable;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineTessellationStateCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public uint patchControlPoints;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineViewportStateCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public uint viewportCount;
		public VkViewport* pViewports;
		public uint scissorCount;
		public VkRect2D* pScissors;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineRasterizationStateCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public VkBool32 depthClampEnable;
		public VkBool32 rasterizerDiscardEnable;
		public VkPolygonMode polygonMode;
		public VkCullModeFlags cullMode;
		public VkFrontFace frontFace;
		public VkBool32 depthBiasEnable;
		public float depthBiasConstantFactor;
		public float depthBiasClamp;
		public float depthBiasSlopeFactor;
		public float lineWidth;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineMultisampleStateCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public VkSampleCountFlags rasterizationSamples;
		public VkBool32 sampleShadingEnable;
		public float minSampleShading;
		public uint* pSampleMask;
		public VkBool32 alphaToCoverageEnable;
		public VkBool32 alphaToOneEnable;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineColorBlendAttachmentState
	{
		public VkBool32 blendEnable;
		public VkBlendFactor srcColorBlendFactor;
		public VkBlendFactor dstColorBlendFactor;
		public VkBlendOp colorBlendOp;
		public VkBlendFactor srcAlphaBlendFactor;
		public VkBlendFactor dstAlphaBlendFactor;
		public VkBlendOp alphaBlendOp;
		public VkColorComponentFlags colorWriteMask;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineColorBlendStateCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipelineColorBlendStateCreateFlags flags;
		public VkBool32 logicOpEnable;
		public VkLogicOp logicOp;
		public uint attachmentCount;
		public VkPipelineColorBlendAttachmentState* pAttachments;
		public float blendConstants_0;
		public float blendConstants_1;
		public float blendConstants_2;
		public float blendConstants_3;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineDynamicStateCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public uint dynamicStateCount;
		public VkDynamicState* pDynamicStates;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkStencilOpState
	{
		public VkStencilOp failOp;
		public VkStencilOp passOp;
		public VkStencilOp depthFailOp;
		public VkCompareOp compareOp;
		public uint compareMask;
		public uint writeMask;
		public uint reference;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineDepthStencilStateCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipelineDepthStencilStateCreateFlags flags;
		public VkBool32 depthTestEnable;
		public VkBool32 depthWriteEnable;
		public VkCompareOp depthCompareOp;
		public VkBool32 depthBoundsTestEnable;
		public VkBool32 stencilTestEnable;
		public VkStencilOpState front;
		public VkStencilOpState back;
		public float minDepthBounds;
		public float maxDepthBounds;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkGraphicsPipelineCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipelineCreateFlags flags;
		public uint stageCount;
		public VkPipelineShaderStageCreateInfo* pStages;
		public VkPipelineVertexInputStateCreateInfo* pVertexInputState;
		public VkPipelineInputAssemblyStateCreateInfo* pInputAssemblyState;
		public VkPipelineTessellationStateCreateInfo* pTessellationState;
		public VkPipelineViewportStateCreateInfo* pViewportState;
		public VkPipelineRasterizationStateCreateInfo* pRasterizationState;
		public VkPipelineMultisampleStateCreateInfo* pMultisampleState;
		public VkPipelineDepthStencilStateCreateInfo* pDepthStencilState;
		public VkPipelineColorBlendStateCreateInfo* pColorBlendState;
		public VkPipelineDynamicStateCreateInfo* pDynamicState;
		public VkPipelineLayout layout;
		public VkRenderPass renderPass;
		public uint subpass;
		public VkPipeline basePipelineHandle;
		public int basePipelineIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineCacheCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipelineCacheCreateFlags flags;
		public UIntPtr initialDataSize;
		public void* pInitialData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineCacheHeaderVersionOne
	{
		public uint headerSize;
		public VkPipelineCacheHeaderVersion headerVersion;
		public uint vendorID;
		public uint deviceID;
		public fixed byte pipelineCacheUUID[(int)VulkanNative.VK_UUID_SIZE];
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineCacheStageValidationIndexEntry
	{
		public ulong codeSize;
		public ulong codeOffset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineCacheSafetyCriticalIndexEntry
	{
		public fixed byte pipelineIdentifier[(int)VulkanNative.VK_UUID_SIZE];
		public ulong pipelineMemorySize;
		public ulong jsonSize;
		public ulong jsonOffset;
		public uint stageIndexCount;
		public uint stageIndexStride;
		public ulong stageIndexOffset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineCacheHeaderVersionSafetyCriticalOne
	{
		public VkPipelineCacheHeaderVersionOne headerVersionOne;
		public VkPipelineCacheValidationVersion validationVersion;
		public uint implementationData;
		public uint pipelineIndexCount;
		public uint pipelineIndexStride;
		public ulong pipelineIndexOffset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineCacheHeaderVersionDataGraphQCOM
	{
		public uint headerSize;
		public VkPipelineCacheHeaderVersion headerVersion;
		public VkDataGraphModelCacheTypeQCOM cacheType;
		public uint cacheVersion;
		public fixed uint toolchainVersion[(int)VulkanNative.VK_DATA_GRAPH_MODEL_TOOLCHAIN_VERSION_LENGTH_QCOM];
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPushConstantRange
	{
		public VkShaderStageFlags stageFlags;
		public uint offset;
		public uint size;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineBinaryCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipelineBinaryKeysAndDataKHR* pKeysAndDataInfo;
		public VkPipeline pipeline;
		public VkPipelineCreateInfoKHR* pPipelineCreateInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineBinaryHandlesInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint pipelineBinaryCount;
		public VkPipelineBinaryKHR* pPipelineBinaries;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineBinaryDataKHR
	{
		public UIntPtr dataSize;
		public void* pData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineBinaryKeysAndDataKHR
	{
		public uint binaryCount;
		public VkPipelineBinaryKeyKHR* pPipelineBinaryKeys;
		public VkPipelineBinaryDataKHR* pPipelineBinaryData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineBinaryKeyKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint keySize;
		public fixed byte key[(int)VulkanNative.VK_MAX_PIPELINE_BINARY_KEY_SIZE_KHR];
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineBinaryInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint binaryCount;
		public VkPipelineBinaryKHR* pPipelineBinaries;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkReleaseCapturedPipelineDataInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipeline pipeline;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineBinaryDataInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipelineBinaryKHR pipelineBinary;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineLayoutCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipelineLayoutCreateFlags flags;
		public uint setLayoutCount;
		public VkDescriptorSetLayout* pSetLayouts;
		public uint pushConstantRangeCount;
		public VkPushConstantRange* pPushConstantRanges;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSamplerCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSamplerCreateFlags flags;
		public VkFilter magFilter;
		public VkFilter minFilter;
		public VkSamplerMipmapMode mipmapMode;
		public VkSamplerAddressMode addressModeU;
		public VkSamplerAddressMode addressModeV;
		public VkSamplerAddressMode addressModeW;
		public float mipLodBias;
		public VkBool32 anisotropyEnable;
		public float maxAnisotropy;
		public VkBool32 compareEnable;
		public VkCompareOp compareOp;
		public float minLod;
		public float maxLod;
		public VkBorderColor borderColor;
		public VkBool32 unnormalizedCoordinates;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCommandPoolCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkCommandPoolCreateFlags flags;
		public uint queueFamilyIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCommandBufferAllocateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkCommandPool commandPool;
		public VkCommandBufferLevel level;
		public uint commandBufferCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCommandBufferInheritanceInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkRenderPass renderPass;
		public uint subpass;
		public VkFramebuffer framebuffer;
		public VkBool32 occlusionQueryEnable;
		public VkQueryControlFlags queryFlags;
		public VkQueryPipelineStatisticFlags pipelineStatistics;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCommandBufferBeginInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkCommandBufferUsageFlags flags;
		public VkCommandBufferInheritanceInfo* pInheritanceInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderPassBeginInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkRenderPass renderPass;
		public VkFramebuffer framebuffer;
		public VkRect2D renderArea;
		public uint clearValueCount;
		public VkClearValue* pClearValues;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkClearDepthStencilValue
	{
		public float depth;
		public uint stencil;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkClearAttachment
	{
		public VkImageAspectFlags aspectMask;
		public uint colorAttachment;
		public VkClearValue clearValue;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAttachmentDescription
	{
		public VkAttachmentDescriptionFlags flags;
		public VkFormat format;
		public VkSampleCountFlags samples;
		public VkAttachmentLoadOp loadOp;
		public VkAttachmentStoreOp storeOp;
		public VkAttachmentLoadOp stencilLoadOp;
		public VkAttachmentStoreOp stencilStoreOp;
		public VkImageLayout initialLayout;
		public VkImageLayout finalLayout;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAttachmentReference
	{
		public uint attachment;
		public VkImageLayout layout;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSubpassDescription
	{
		public VkSubpassDescriptionFlags flags;
		public VkPipelineBindPoint pipelineBindPoint;
		public uint inputAttachmentCount;
		public VkAttachmentReference* pInputAttachments;
		public uint colorAttachmentCount;
		public VkAttachmentReference* pColorAttachments;
		public VkAttachmentReference* pResolveAttachments;
		public VkAttachmentReference* pDepthStencilAttachment;
		public uint preserveAttachmentCount;
		public uint* pPreserveAttachments;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSubpassDependency
	{
		public uint srcSubpass;
		public uint dstSubpass;
		public VkPipelineStageFlags srcStageMask;
		public VkPipelineStageFlags dstStageMask;
		public VkAccessFlags srcAccessMask;
		public VkAccessFlags dstAccessMask;
		public VkDependencyFlags dependencyFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderPassCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkRenderPassCreateFlags flags;
		public uint attachmentCount;
		public VkAttachmentDescription* pAttachments;
		public uint subpassCount;
		public VkSubpassDescription* pSubpasses;
		public uint dependencyCount;
		public VkSubpassDependency* pDependencies;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkEventCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkEventCreateFlags flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkFenceCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFenceCreateFlags flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceFeatures
	{
		public VkBool32 robustBufferAccess;
		public VkBool32 fullDrawIndexUint32;
		public VkBool32 imageCubeArray;
		public VkBool32 independentBlend;
		public VkBool32 geometryShader;
		public VkBool32 tessellationShader;
		public VkBool32 sampleRateShading;
		public VkBool32 dualSrcBlend;
		public VkBool32 logicOp;
		public VkBool32 multiDrawIndirect;
		public VkBool32 drawIndirectFirstInstance;
		public VkBool32 depthClamp;
		public VkBool32 depthBiasClamp;
		public VkBool32 fillModeNonSolid;
		public VkBool32 depthBounds;
		public VkBool32 wideLines;
		public VkBool32 largePoints;
		public VkBool32 alphaToOne;
		public VkBool32 multiViewport;
		public VkBool32 samplerAnisotropy;
		public VkBool32 textureCompressionETC2;
		public VkBool32 textureCompressionASTC_LDR;
		public VkBool32 textureCompressionBC;
		public VkBool32 occlusionQueryPrecise;
		public VkBool32 pipelineStatisticsQuery;
		public VkBool32 vertexPipelineStoresAndAtomics;
		public VkBool32 fragmentStoresAndAtomics;
		public VkBool32 shaderTessellationAndGeometryPointSize;
		public VkBool32 shaderImageGatherExtended;
		public VkBool32 shaderStorageImageExtendedFormats;
		public VkBool32 shaderStorageImageMultisample;
		public VkBool32 shaderStorageImageReadWithoutFormat;
		public VkBool32 shaderStorageImageWriteWithoutFormat;
		public VkBool32 shaderUniformBufferArrayDynamicIndexing;
		public VkBool32 shaderSampledImageArrayDynamicIndexing;
		public VkBool32 shaderStorageBufferArrayDynamicIndexing;
		public VkBool32 shaderStorageImageArrayDynamicIndexing;
		public VkBool32 shaderClipDistance;
		public VkBool32 shaderCullDistance;
		public VkBool32 shaderFloat64;
		public VkBool32 shaderInt64;
		public VkBool32 shaderInt16;
		public VkBool32 shaderResourceResidency;
		public VkBool32 shaderResourceMinLod;
		public VkBool32 sparseBinding;
		public VkBool32 sparseResidencyBuffer;
		public VkBool32 sparseResidencyImage2D;
		public VkBool32 sparseResidencyImage3D;
		public VkBool32 sparseResidency2Samples;
		public VkBool32 sparseResidency4Samples;
		public VkBool32 sparseResidency8Samples;
		public VkBool32 sparseResidency16Samples;
		public VkBool32 sparseResidencyAliased;
		public VkBool32 variableMultisampleRate;
		public VkBool32 inheritedQueries;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceSparseProperties
	{
		public VkBool32 residencyStandard2DBlockShape;
		public VkBool32 residencyStandard2DMultisampleBlockShape;
		public VkBool32 residencyStandard3DBlockShape;
		public VkBool32 residencyAlignedMipSize;
		public VkBool32 residencyNonResidentStrict;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceLimits
	{
		public uint maxImageDimension1D;
		public uint maxImageDimension2D;
		public uint maxImageDimension3D;
		public uint maxImageDimensionCube;
		public uint maxImageArrayLayers;
		public uint maxTexelBufferElements;
		public uint maxUniformBufferRange;
		public uint maxStorageBufferRange;
		public uint maxPushConstantsSize;
		public uint maxMemoryAllocationCount;
		public uint maxSamplerAllocationCount;
		public ulong bufferImageGranularity;
		public ulong sparseAddressSpaceSize;
		public uint maxBoundDescriptorSets;
		public uint maxPerStageDescriptorSamplers;
		public uint maxPerStageDescriptorUniformBuffers;
		public uint maxPerStageDescriptorStorageBuffers;
		public uint maxPerStageDescriptorSampledImages;
		public uint maxPerStageDescriptorStorageImages;
		public uint maxPerStageDescriptorInputAttachments;
		public uint maxPerStageResources;
		public uint maxDescriptorSetSamplers;
		public uint maxDescriptorSetUniformBuffers;
		public uint maxDescriptorSetUniformBuffersDynamic;
		public uint maxDescriptorSetStorageBuffers;
		public uint maxDescriptorSetStorageBuffersDynamic;
		public uint maxDescriptorSetSampledImages;
		public uint maxDescriptorSetStorageImages;
		public uint maxDescriptorSetInputAttachments;
		public uint maxVertexInputAttributes;
		public uint maxVertexInputBindings;
		public uint maxVertexInputAttributeOffset;
		public uint maxVertexInputBindingStride;
		public uint maxVertexOutputComponents;
		public uint maxTessellationGenerationLevel;
		public uint maxTessellationPatchSize;
		public uint maxTessellationControlPerVertexInputComponents;
		public uint maxTessellationControlPerVertexOutputComponents;
		public uint maxTessellationControlPerPatchOutputComponents;
		public uint maxTessellationControlTotalOutputComponents;
		public uint maxTessellationEvaluationInputComponents;
		public uint maxTessellationEvaluationOutputComponents;
		public uint maxGeometryShaderInvocations;
		public uint maxGeometryInputComponents;
		public uint maxGeometryOutputComponents;
		public uint maxGeometryOutputVertices;
		public uint maxGeometryTotalOutputComponents;
		public uint maxFragmentInputComponents;
		public uint maxFragmentOutputAttachments;
		public uint maxFragmentDualSrcAttachments;
		public uint maxFragmentCombinedOutputResources;
		public uint maxComputeSharedMemorySize;
		public uint maxComputeWorkGroupCount_0;
		public uint maxComputeWorkGroupCount_1;
		public uint maxComputeWorkGroupCount_2;
		public uint maxComputeWorkGroupInvocations;
		public uint maxComputeWorkGroupSize_0;
		public uint maxComputeWorkGroupSize_1;
		public uint maxComputeWorkGroupSize_2;
		public uint subPixelPrecisionBits;
		public uint subTexelPrecisionBits;
		public uint mipmapPrecisionBits;
		public uint maxDrawIndexedIndexValue;
		public uint maxDrawIndirectCount;
		public float maxSamplerLodBias;
		public float maxSamplerAnisotropy;
		public uint maxViewports;
		public uint maxViewportDimensions_0;
		public uint maxViewportDimensions_1;
		public float viewportBoundsRange_0;
		public float viewportBoundsRange_1;
		public uint viewportSubPixelBits;
		public UIntPtr minMemoryMapAlignment;
		public ulong minTexelBufferOffsetAlignment;
		public ulong minUniformBufferOffsetAlignment;
		public ulong minStorageBufferOffsetAlignment;
		public int minTexelOffset;
		public uint maxTexelOffset;
		public int minTexelGatherOffset;
		public uint maxTexelGatherOffset;
		public float minInterpolationOffset;
		public float maxInterpolationOffset;
		public uint subPixelInterpolationOffsetBits;
		public uint maxFramebufferWidth;
		public uint maxFramebufferHeight;
		public uint maxFramebufferLayers;
		public VkSampleCountFlags framebufferColorSampleCounts;
		public VkSampleCountFlags framebufferDepthSampleCounts;
		public VkSampleCountFlags framebufferStencilSampleCounts;
		public VkSampleCountFlags framebufferNoAttachmentsSampleCounts;
		public uint maxColorAttachments;
		public VkSampleCountFlags sampledImageColorSampleCounts;
		public VkSampleCountFlags sampledImageIntegerSampleCounts;
		public VkSampleCountFlags sampledImageDepthSampleCounts;
		public VkSampleCountFlags sampledImageStencilSampleCounts;
		public VkSampleCountFlags storageImageSampleCounts;
		public uint maxSampleMaskWords;
		public VkBool32 timestampComputeAndGraphics;
		public float timestampPeriod;
		public uint maxClipDistances;
		public uint maxCullDistances;
		public uint maxCombinedClipAndCullDistances;
		public uint discreteQueuePriorities;
		public float pointSizeRange_0;
		public float pointSizeRange_1;
		public float lineWidthRange_0;
		public float lineWidthRange_1;
		public float pointSizeGranularity;
		public float lineWidthGranularity;
		public VkBool32 strictLines;
		public VkBool32 standardSampleLocations;
		public ulong optimalBufferCopyOffsetAlignment;
		public ulong optimalBufferCopyRowPitchAlignment;
		public ulong nonCoherentAtomSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSemaphoreCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkQueryPoolCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkQueryPoolCreateFlags flags;
		public VkQueryType queryType;
		public uint queryCount;
		public VkQueryPipelineStatisticFlags pipelineStatistics;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkFramebufferCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFramebufferCreateFlags flags;
		public VkRenderPass renderPass;
		public uint attachmentCount;
		public VkImageView* pAttachments;
		public uint width;
		public uint height;
		public uint layers;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDrawIndirectCommand
	{
		public uint vertexCount;
		public uint instanceCount;
		public uint firstVertex;
		public uint firstInstance;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDrawIndexedIndirectCommand
	{
		public uint indexCount;
		public uint instanceCount;
		public uint firstIndex;
		public int vertexOffset;
		public uint firstInstance;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDispatchIndirectCommand
	{
		public uint x;
		public uint y;
		public uint z;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMultiDrawInfoEXT
	{
		public uint firstVertex;
		public uint vertexCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMultiDrawIndexedInfoEXT
	{
		public uint firstIndex;
		public uint indexCount;
		public int vertexOffset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSubmitInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint waitSemaphoreCount;
		public VkSemaphore* pWaitSemaphores;
		public VkPipelineStageFlags* pWaitDstStageMask;
		public uint commandBufferCount;
		public VkCommandBuffer* pCommandBuffers;
		public uint signalSemaphoreCount;
		public VkSemaphore* pSignalSemaphores;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDisplayPropertiesKHR
	{
		public VkDisplayKHR display;
		public byte* displayName;
		public VkExtent2D physicalDimensions;
		public VkExtent2D physicalResolution;
		public VkSurfaceTransformFlagsKHR supportedTransforms;
		public VkBool32 planeReorderPossible;
		public VkBool32 persistentContent;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDisplayPlanePropertiesKHR
	{
		public VkDisplayKHR currentDisplay;
		public uint currentStackIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDisplayModeParametersKHR
	{
		public VkExtent2D visibleRegion;
		public uint refreshRate;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDisplayModePropertiesKHR
	{
		public VkDisplayModeKHR displayMode;
		public VkDisplayModeParametersKHR parameters;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDisplayModeCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public VkDisplayModeParametersKHR parameters;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDisplayPlaneCapabilitiesKHR
	{
		public VkDisplayPlaneAlphaFlagsKHR supportedAlpha;
		public VkOffset2D minSrcPosition;
		public VkOffset2D maxSrcPosition;
		public VkExtent2D minSrcExtent;
		public VkExtent2D maxSrcExtent;
		public VkOffset2D minDstPosition;
		public VkOffset2D maxDstPosition;
		public VkExtent2D minDstExtent;
		public VkExtent2D maxDstExtent;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDisplaySurfaceCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public VkDisplayModeKHR displayMode;
		public uint planeIndex;
		public uint planeStackIndex;
		public VkSurfaceTransformFlagsKHR transform;
		public float globalAlpha;
		public VkDisplayPlaneAlphaFlagsKHR alphaMode;
		public VkExtent2D imageExtent;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDisplaySurfaceStereoCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDisplaySurfaceStereoTypeNV stereoType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDisplayPresentInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkRect2D srcRect;
		public VkRect2D dstRect;
		public VkBool32 persistent;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSurfaceCapabilitiesKHR
	{
		public uint minImageCount;
		public uint maxImageCount;
		public VkExtent2D currentExtent;
		public VkExtent2D minImageExtent;
		public VkExtent2D maxImageExtent;
		public uint maxImageArrayLayers;
		public VkSurfaceTransformFlagsKHR supportedTransforms;
		public VkSurfaceTransformFlagsKHR currentTransform;
		public VkCompositeAlphaFlagsKHR supportedCompositeAlpha;
		public VkImageUsageFlags supportedUsageFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAndroidSurfaceCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public IntPtr window;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkViSurfaceCreateInfoNN
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public void* window;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkWaylandSurfaceCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public IntPtr display;
		public IntPtr surface;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkUbmSurfaceCreateInfoSEC
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public IntPtr device;
		public IntPtr surface;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkWin32SurfaceCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public IntPtr hinstance;
		public IntPtr hwnd;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkXlibSurfaceCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public IntPtr dpy;
		public IntPtr window;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkXcbSurfaceCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public IntPtr connection;
		public IntPtr window;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDirectFBSurfaceCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public IntPtr dfb;
		public IntPtr surface;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImagePipeSurfaceCreateInfoFUCHSIA
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public IntPtr imagePipeHandle;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkStreamDescriptorSurfaceCreateInfoGGP
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public IntPtr streamDescriptor;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkScreenSurfaceCreateInfoQNX
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public IntPtr context;
		public IntPtr window;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSurfaceFormatKHR
	{
		public VkFormat format;
		public VkColorSpaceKHR colorSpace;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSwapchainCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSwapchainCreateFlagsKHR flags;
		public VkSurfaceKHR surface;
		public uint minImageCount;
		public VkFormat imageFormat;
		public VkColorSpaceKHR imageColorSpace;
		public VkExtent2D imageExtent;
		public uint imageArrayLayers;
		public VkImageUsageFlags imageUsage;
		public VkSharingMode imageSharingMode;
		public uint queueFamilyIndexCount;
		public uint* pQueueFamilyIndices;
		public VkSurfaceTransformFlagsKHR preTransform;
		public VkCompositeAlphaFlagsKHR compositeAlpha;
		public VkPresentModeKHR presentMode;
		public VkBool32 clipped;
		public VkSwapchainKHR oldSwapchain;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPresentInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint waitSemaphoreCount;
		public VkSemaphore* pWaitSemaphores;
		public uint swapchainCount;
		public VkSwapchainKHR* pSwapchains;
		public uint* pImageIndices;
		public VkResult* pResults;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDebugReportCallbackCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDebugReportFlagsEXT flags;
		public IntPtr pfnCallback;
		public void* pUserData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkValidationFlagsEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint disabledValidationCheckCount;
		public VkValidationCheckEXT* pDisabledValidationChecks;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkValidationFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint enabledValidationFeatureCount;
		public VkValidationFeatureEnableEXT* pEnabledValidationFeatures;
		public uint disabledValidationFeatureCount;
		public VkValidationFeatureDisableEXT* pDisabledValidationFeatures;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkLayerSettingsCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint settingCount;
		public VkLayerSettingEXT* pSettings;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkLayerSettingEXT
	{
		public byte* pLayerName;
		public byte* pSettingName;
		public VkLayerSettingTypeEXT type;
		public uint valueCount;
		public void* pValues;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkApplicationParametersEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint vendorID;
		public uint deviceID;
		public uint key;
		public ulong value;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineRasterizationStateRasterizationOrderAMD
	{
		public VkStructureType sType;
		public void* pNext;
		public VkRasterizationOrderAMD rasterizationOrder;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDebugMarkerObjectNameInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDebugReportObjectTypeEXT objectType;
		public ulong vkObject;
		public byte* pObjectName;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDebugMarkerObjectTagInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDebugReportObjectTypeEXT objectType;
		public ulong vkObject;
		public ulong tagName;
		public UIntPtr tagSize;
		public void* pTag;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDebugMarkerMarkerInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public byte* pMarkerName;
		public float color_0;
		public float color_1;
		public float color_2;
		public float color_3;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDedicatedAllocationImageCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 dedicatedAllocation;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDedicatedAllocationBufferCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 dedicatedAllocation;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDedicatedAllocationMemoryAllocateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImage image;
		public VkBuffer buffer;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExternalImageFormatPropertiesNV
	{
		public VkImageFormatProperties imageFormatProperties;
		public VkExternalMemoryFeatureFlagsNV externalMemoryFeatures;
		public VkExternalMemoryHandleTypeFlagsNV exportFromImportedHandleTypes;
		public VkExternalMemoryHandleTypeFlagsNV compatibleHandleTypes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExternalMemoryImageCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExternalMemoryHandleTypeFlagsNV handleTypes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExportMemoryAllocateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExternalMemoryHandleTypeFlagsNV handleTypes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImportMemoryWin32HandleInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExternalMemoryHandleTypeFlagsNV handleType;
		public IntPtr handle;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExportMemoryWin32HandleInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr pAttributes;
		public IntPtr dwAccess;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExportMemorySciBufInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr pAttributes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImportMemorySciBufInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExternalMemoryHandleTypeFlags handleType;
		public IntPtr handle;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryGetSciBufInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceMemory memory;
		public VkExternalMemoryHandleTypeFlags handleType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemorySciBufPropertiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint memoryTypeBits;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceExternalMemorySciBufFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 sciBufImport;
		public VkBool32 sciBufExport;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkWin32KeyedMutexAcquireReleaseInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint acquireCount;
		public VkDeviceMemory* pAcquireSyncs;
		public ulong* pAcquireKeys;
		public uint* pAcquireTimeoutMilliseconds;
		public uint releaseCount;
		public VkDeviceMemory* pReleaseSyncs;
		public ulong* pReleaseKeys;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDeviceGeneratedCommandsFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 deviceGeneratedCommands;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPushConstantBankInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint bank;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePushConstantBankFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 pushConstantBank;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePushConstantBankPropertiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxGraphicsPushConstantBanks;
		public uint maxComputePushConstantBanks;
		public uint maxGraphicsPushDataBanks;
		public uint maxComputePushDataBanks;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDeviceGeneratedCommandsComputeFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 deviceGeneratedCompute;
		public VkBool32 deviceGeneratedComputePipelines;
		public VkBool32 deviceGeneratedComputeCaptureReplay;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDevicePrivateDataCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint privateDataSlotRequestCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPrivateDataSlotCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPrivateDataSlotCreateFlags flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePrivateDataFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 privateData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePrivateDataBaseHandleFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 privateDataBaseHandle;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDeviceGeneratedCommandsPropertiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxGraphicsShaderGroupCount;
		public uint maxIndirectSequenceCount;
		public uint maxIndirectCommandsTokenCount;
		public uint maxIndirectCommandsStreamCount;
		public uint maxIndirectCommandsTokenOffset;
		public uint maxIndirectCommandsStreamStride;
		public uint minSequencesCountBufferOffsetAlignment;
		public uint minSequencesIndexBufferOffsetAlignment;
		public uint minIndirectCommandsBufferOffsetAlignment;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceClusterAccelerationStructureFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 clusterAccelerationStructure;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceClusterAccelerationStructurePropertiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxVerticesPerCluster;
		public uint maxTrianglesPerCluster;
		public uint clusterScratchByteAlignment;
		public uint clusterByteAlignment;
		public uint clusterTemplateByteAlignment;
		public uint clusterBottomLevelByteAlignment;
		public uint clusterTemplateBoundsByteAlignment;
		public uint maxClusterGeometryIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkStridedDeviceAddressNV
	{
		public ulong startAddress;
		public ulong strideInBytes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRayTracingPipelineClusterAccelerationStructureCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 allowClusterAccelerationStructure;
	}

	[StructLayout(LayoutKind.Explicit)]
	public unsafe partial struct VkClusterAccelerationStructureGeometryIndexAndGeometryFlagsNV
	{
		[FieldOffset(0)]
		public uint geometryIndex;
		[FieldOffset(3)]
		public uint reserved;
		[FieldOffset(3)]
		public uint geometryFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkClusterAccelerationStructureMoveObjectsInfoNV
	{
		public ulong srcAccelerationStructure;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkClusterAccelerationStructureBuildClustersBottomLevelInfoNV
	{
		public uint clusterReferencesCount;
		public uint clusterReferencesStride;
		public ulong clusterReferences;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkClusterAccelerationStructureGetTemplateIndicesInfoNV
	{
		public ulong clusterTemplateAddress;
	}

	[StructLayout(LayoutKind.Explicit)]
	public unsafe partial struct VkClusterAccelerationStructureBuildTriangleClusterInfoNV
	{
		[FieldOffset(0)]
		public uint clusterID;
		[FieldOffset(4)]
		public VkClusterAccelerationStructureClusterFlagsNV clusterFlags;
		[FieldOffset(8)]
		public uint triangleCount;
		[FieldOffset(9)]
		public uint vertexCount;
		[FieldOffset(10)]
		public uint positionTruncateBitCount;
		[FieldOffset(10)]
		public uint indexType;
		[FieldOffset(10)]
		public uint opacityMicromapIndexType;
		[FieldOffset(10)]
		public VkClusterAccelerationStructureGeometryIndexAndGeometryFlagsNV baseGeometryIndexAndGeometryFlags;
		[FieldOffset(13)]
		public ushort indexBufferStride;
		[FieldOffset(15)]
		public ushort vertexBufferStride;
		[FieldOffset(17)]
		public ushort geometryIndexAndFlagsBufferStride;
		[FieldOffset(19)]
		public ushort opacityMicromapIndexBufferStride;
		[FieldOffset(21)]
		public ulong indexBuffer;
		[FieldOffset(25)]
		public ulong vertexBuffer;
		[FieldOffset(29)]
		public ulong geometryIndexAndFlagsBuffer;
		[FieldOffset(33)]
		public ulong opacityMicromapArray;
		[FieldOffset(37)]
		public ulong opacityMicromapIndexBuffer;
	}

	[StructLayout(LayoutKind.Explicit)]
	public unsafe partial struct VkClusterAccelerationStructureBuildTriangleClusterTemplateInfoNV
	{
		[FieldOffset(0)]
		public uint clusterID;
		[FieldOffset(4)]
		public VkClusterAccelerationStructureClusterFlagsNV clusterFlags;
		[FieldOffset(8)]
		public uint triangleCount;
		[FieldOffset(9)]
		public uint vertexCount;
		[FieldOffset(10)]
		public uint positionTruncateBitCount;
		[FieldOffset(10)]
		public uint indexType;
		[FieldOffset(10)]
		public uint opacityMicromapIndexType;
		[FieldOffset(10)]
		public VkClusterAccelerationStructureGeometryIndexAndGeometryFlagsNV baseGeometryIndexAndGeometryFlags;
		[FieldOffset(13)]
		public ushort indexBufferStride;
		[FieldOffset(15)]
		public ushort vertexBufferStride;
		[FieldOffset(17)]
		public ushort geometryIndexAndFlagsBufferStride;
		[FieldOffset(19)]
		public ushort opacityMicromapIndexBufferStride;
		[FieldOffset(21)]
		public ulong indexBuffer;
		[FieldOffset(25)]
		public ulong vertexBuffer;
		[FieldOffset(29)]
		public ulong geometryIndexAndFlagsBuffer;
		[FieldOffset(33)]
		public ulong opacityMicromapArray;
		[FieldOffset(37)]
		public ulong opacityMicromapIndexBuffer;
		[FieldOffset(41)]
		public ulong instantiationBoundingBoxLimit;
	}

	[StructLayout(LayoutKind.Explicit)]
	public unsafe partial struct VkClusterAccelerationStructureInstantiateClusterInfoNV
	{
		[FieldOffset(0)]
		public uint clusterIdOffset;
		[FieldOffset(4)]
		public uint geometryIndexOffset;
		[FieldOffset(7)]
		public uint reserved;
		[FieldOffset(8)]
		public ulong clusterTemplateAddress;
		[FieldOffset(12)]
		public VkStridedDeviceAddressNV vertexBuffer;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkClusterAccelerationStructureClustersBottomLevelInputNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxTotalClusterCount;
		public uint maxClusterCountPerAccelerationStructure;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkClusterAccelerationStructureTriangleClusterInputNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFormat vertexFormat;
		public uint maxGeometryIndexValue;
		public uint maxClusterUniqueGeometryCount;
		public uint maxClusterTriangleCount;
		public uint maxClusterVertexCount;
		public uint maxTotalTriangleCount;
		public uint maxTotalVertexCount;
		public uint minPositionTruncateBitCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkClusterAccelerationStructureMoveObjectsInputNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkClusterAccelerationStructureTypeNV type;
		public VkBool32 noMoveOverlap;
		public ulong maxMovedBytes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkClusterAccelerationStructureInputInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxAccelerationStructureCount;
		public VkBuildAccelerationStructureFlagsKHR flags;
		public VkClusterAccelerationStructureOpTypeNV opType;
		public VkClusterAccelerationStructureOpModeNV opMode;
		public VkClusterAccelerationStructureOpInputNV opInput;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkClusterAccelerationStructureCommandsInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkClusterAccelerationStructureInputInfoNV input;
		public ulong dstImplicitData;
		public ulong scratchData;
		public VkStridedDeviceAddressRegionKHR dstAddressesArray;
		public VkStridedDeviceAddressRegionKHR dstSizesArray;
		public VkStridedDeviceAddressRegionKHR srcInfosArray;
		public ulong srcInfosCount;
		public VkClusterAccelerationStructureAddressResolutionFlagsNV addressResolutionFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMultiDrawPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxMultiDrawCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkGraphicsShaderGroupCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint stageCount;
		public VkPipelineShaderStageCreateInfo* pStages;
		public VkPipelineVertexInputStateCreateInfo* pVertexInputState;
		public VkPipelineTessellationStateCreateInfo* pTessellationState;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkGraphicsPipelineShaderGroupsCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint groupCount;
		public VkGraphicsShaderGroupCreateInfoNV* pGroups;
		public uint pipelineCount;
		public VkPipeline* pPipelines;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBindShaderGroupIndirectCommandNV
	{
		public uint groupIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBindIndexBufferIndirectCommandNV
	{
		public ulong bufferAddress;
		public uint size;
		public VkIndexType indexType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBindVertexBufferIndirectCommandNV
	{
		public ulong bufferAddress;
		public uint size;
		public uint stride;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSetStateFlagsIndirectCommandNV
	{
		public uint data;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkIndirectCommandsStreamNV
	{
		public VkBuffer buffer;
		public ulong offset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkIndirectCommandsLayoutTokenNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkIndirectCommandsTokenTypeNV tokenType;
		public uint stream;
		public uint offset;
		public uint vertexBindingUnit;
		public VkBool32 vertexDynamicStride;
		public VkPipelineLayout pushconstantPipelineLayout;
		public VkShaderStageFlags pushconstantShaderStageFlags;
		public uint pushconstantOffset;
		public uint pushconstantSize;
		public VkIndirectStateFlagsNV indirectStateFlags;
		public uint indexTypeCount;
		public VkIndexType* pIndexTypes;
		public uint* pIndexTypeValues;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkIndirectCommandsLayoutCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkIndirectCommandsLayoutUsageFlagsNV flags;
		public VkPipelineBindPoint pipelineBindPoint;
		public uint tokenCount;
		public VkIndirectCommandsLayoutTokenNV* pTokens;
		public uint streamCount;
		public uint* pStreamStrides;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkGeneratedCommandsInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipelineBindPoint pipelineBindPoint;
		public VkPipeline pipeline;
		public VkIndirectCommandsLayoutNV indirectCommandsLayout;
		public uint streamCount;
		public VkIndirectCommandsStreamNV* pStreams;
		public uint sequencesCount;
		public VkBuffer preprocessBuffer;
		public ulong preprocessOffset;
		public ulong preprocessSize;
		public VkBuffer sequencesCountBuffer;
		public ulong sequencesCountOffset;
		public VkBuffer sequencesIndexBuffer;
		public ulong sequencesIndexOffset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkGeneratedCommandsMemoryRequirementsInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipelineBindPoint pipelineBindPoint;
		public VkPipeline pipeline;
		public VkIndirectCommandsLayoutNV indirectCommandsLayout;
		public uint maxSequencesCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineIndirectDeviceAddressInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipelineBindPoint pipelineBindPoint;
		public VkPipeline pipeline;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBindPipelineIndirectCommandNV
	{
		public ulong pipelineAddress;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceFeatures2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPhysicalDeviceFeatures features;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceProperties2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPhysicalDeviceProperties properties;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkFormatProperties2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFormatProperties formatProperties;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageFormatProperties2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageFormatProperties imageFormatProperties;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceImageFormatInfo2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFormat format;
		public VkImageType type;
		public VkImageTiling tiling;
		public VkImageUsageFlags usage;
		public VkImageCreateFlags flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkQueueFamilyProperties2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkQueueFamilyProperties queueFamilyProperties;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMemoryProperties2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPhysicalDeviceMemoryProperties memoryProperties;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSparseImageFormatProperties2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSparseImageFormatProperties properties;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceSparseImageFormatInfo2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFormat format;
		public VkImageType type;
		public VkSampleCountFlags samples;
		public VkImageUsageFlags usage;
		public VkImageTiling tiling;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePushDescriptorProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxPushDescriptors;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkConformanceVersion
	{
		public byte major;
		public byte minor;
		public byte subminor;
		public byte patch;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDriverProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDriverId driverID;
		public fixed byte driverName[(int)VulkanNative.VK_MAX_DRIVER_NAME_SIZE];
		public fixed byte driverInfo[(int)VulkanNative.VK_MAX_DRIVER_INFO_SIZE];
		public VkConformanceVersion conformanceVersion;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPresentRegionsKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint swapchainCount;
		public VkPresentRegionKHR* pRegions;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPresentRegionKHR
	{
		public uint rectangleCount;
		public VkRectLayerKHR* pRectangles;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRectLayerKHR
	{
		public VkOffset2D offset;
		public VkExtent2D extent;
		public uint layer;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVariablePointersFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 variablePointersStorageBuffer;
		public VkBool32 variablePointers;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExternalMemoryProperties
	{
		public VkExternalMemoryFeatureFlags externalMemoryFeatures;
		public VkExternalMemoryHandleTypeFlags exportFromImportedHandleTypes;
		public VkExternalMemoryHandleTypeFlags compatibleHandleTypes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceExternalImageFormatInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExternalMemoryHandleTypeFlags handleType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExternalImageFormatProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExternalMemoryProperties externalMemoryProperties;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceExternalBufferInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBufferCreateFlags flags;
		public VkBufferUsageFlags usage;
		public VkExternalMemoryHandleTypeFlags handleType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExternalBufferProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExternalMemoryProperties externalMemoryProperties;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceIDProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public fixed byte deviceUUID[(int)VulkanNative.VK_UUID_SIZE];
		public fixed byte driverUUID[(int)VulkanNative.VK_UUID_SIZE];
		public fixed byte deviceLUID[(int)VulkanNative.VK_LUID_SIZE];
		public uint deviceNodeMask;
		public VkBool32 deviceLUIDValid;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExternalMemoryImageCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExternalMemoryHandleTypeFlags handleTypes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExternalMemoryBufferCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExternalMemoryHandleTypeFlags handleTypes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExportMemoryAllocateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExternalMemoryHandleTypeFlags handleTypes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImportMemoryWin32HandleInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExternalMemoryHandleTypeFlags handleType;
		public IntPtr handle;
		public IntPtr name;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExportMemoryWin32HandleInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr pAttributes;
		public IntPtr dwAccess;
		public IntPtr name;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImportMemoryZirconHandleInfoFUCHSIA
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExternalMemoryHandleTypeFlags handleType;
		public IntPtr handle;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryZirconHandlePropertiesFUCHSIA
	{
		public VkStructureType sType;
		public void* pNext;
		public uint memoryTypeBits;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryGetZirconHandleInfoFUCHSIA
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceMemory memory;
		public VkExternalMemoryHandleTypeFlags handleType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryWin32HandlePropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint memoryTypeBits;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryGetWin32HandleInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceMemory memory;
		public VkExternalMemoryHandleTypeFlags handleType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImportMemoryFdInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExternalMemoryHandleTypeFlags handleType;
		public int fd;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryFdPropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint memoryTypeBits;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryGetFdInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceMemory memory;
		public VkExternalMemoryHandleTypeFlags handleType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkWin32KeyedMutexAcquireReleaseInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint acquireCount;
		public VkDeviceMemory* pAcquireSyncs;
		public ulong* pAcquireKeys;
		public uint* pAcquireTimeouts;
		public uint releaseCount;
		public VkDeviceMemory* pReleaseSyncs;
		public ulong* pReleaseKeys;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImportMemoryMetalHandleInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExternalMemoryHandleTypeFlags handleType;
		public void* handle;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryMetalHandlePropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint memoryTypeBits;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryGetMetalHandleInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceMemory memory;
		public VkExternalMemoryHandleTypeFlags handleType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceExternalSemaphoreInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExternalSemaphoreHandleTypeFlags handleType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExternalSemaphoreProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExternalSemaphoreHandleTypeFlags exportFromImportedHandleTypes;
		public VkExternalSemaphoreHandleTypeFlags compatibleHandleTypes;
		public VkExternalSemaphoreFeatureFlags externalSemaphoreFeatures;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExportSemaphoreCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExternalSemaphoreHandleTypeFlags handleTypes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImportSemaphoreWin32HandleInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSemaphore semaphore;
		public VkSemaphoreImportFlags flags;
		public VkExternalSemaphoreHandleTypeFlags handleType;
		public IntPtr handle;
		public IntPtr name;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExportSemaphoreWin32HandleInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr pAttributes;
		public IntPtr dwAccess;
		public IntPtr name;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkD3D12FenceSubmitInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint waitSemaphoreValuesCount;
		public ulong* pWaitSemaphoreValues;
		public uint signalSemaphoreValuesCount;
		public ulong* pSignalSemaphoreValues;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSemaphoreGetWin32HandleInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSemaphore semaphore;
		public VkExternalSemaphoreHandleTypeFlags handleType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImportSemaphoreFdInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSemaphore semaphore;
		public VkSemaphoreImportFlags flags;
		public VkExternalSemaphoreHandleTypeFlags handleType;
		public int fd;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSemaphoreGetFdInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSemaphore semaphore;
		public VkExternalSemaphoreHandleTypeFlags handleType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImportSemaphoreZirconHandleInfoFUCHSIA
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSemaphore semaphore;
		public VkSemaphoreImportFlags flags;
		public VkExternalSemaphoreHandleTypeFlags handleType;
		public IntPtr zirconHandle;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSemaphoreGetZirconHandleInfoFUCHSIA
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSemaphore semaphore;
		public VkExternalSemaphoreHandleTypeFlags handleType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceExternalFenceInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExternalFenceHandleTypeFlags handleType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExternalFenceProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExternalFenceHandleTypeFlags exportFromImportedHandleTypes;
		public VkExternalFenceHandleTypeFlags compatibleHandleTypes;
		public VkExternalFenceFeatureFlags externalFenceFeatures;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExportFenceCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExternalFenceHandleTypeFlags handleTypes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImportFenceWin32HandleInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFence fence;
		public VkFenceImportFlags flags;
		public VkExternalFenceHandleTypeFlags handleType;
		public IntPtr handle;
		public IntPtr name;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExportFenceWin32HandleInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr pAttributes;
		public IntPtr dwAccess;
		public IntPtr name;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkFenceGetWin32HandleInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFence fence;
		public VkExternalFenceHandleTypeFlags handleType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImportFenceFdInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFence fence;
		public VkFenceImportFlags flags;
		public VkExternalFenceHandleTypeFlags handleType;
		public int fd;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkFenceGetFdInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFence fence;
		public VkExternalFenceHandleTypeFlags handleType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExportFenceSciSyncInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr pAttributes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImportFenceSciSyncInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFence fence;
		public VkExternalFenceHandleTypeFlags handleType;
		public void* handle;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkFenceGetSciSyncInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFence fence;
		public VkExternalFenceHandleTypeFlags handleType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExportSemaphoreSciSyncInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr pAttributes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImportSemaphoreSciSyncInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSemaphore semaphore;
		public VkExternalSemaphoreHandleTypeFlags handleType;
		public void* handle;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSemaphoreGetSciSyncInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSemaphore semaphore;
		public VkExternalSemaphoreHandleTypeFlags handleType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSciSyncAttributesInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSciSyncClientTypeNV clientType;
		public VkSciSyncPrimitiveTypeNV primitiveType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceExternalSciSyncFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 sciSyncFence;
		public VkBool32 sciSyncSemaphore;
		public VkBool32 sciSyncImport;
		public VkBool32 sciSyncExport;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceExternalSciSync2FeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 sciSyncFence;
		public VkBool32 sciSyncSemaphore2;
		public VkBool32 sciSyncImport;
		public VkBool32 sciSyncExport;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSemaphoreSciSyncPoolCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr handle;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSemaphoreSciSyncCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSemaphoreSciSyncPoolNV semaphorePool;
		public IntPtr pFence;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceSemaphoreSciSyncPoolReservationCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint semaphoreSciSyncPoolRequestCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMultiviewFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 multiview;
		public VkBool32 multiviewGeometryShader;
		public VkBool32 multiviewTessellationShader;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMultiviewProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxMultiviewViewCount;
		public uint maxMultiviewInstanceIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderPassMultiviewCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint subpassCount;
		public uint* pViewMasks;
		public uint dependencyCount;
		public int* pViewOffsets;
		public uint correlationMaskCount;
		public uint* pCorrelationMasks;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSurfaceCapabilities2EXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint minImageCount;
		public uint maxImageCount;
		public VkExtent2D currentExtent;
		public VkExtent2D minImageExtent;
		public VkExtent2D maxImageExtent;
		public uint maxImageArrayLayers;
		public VkSurfaceTransformFlagsKHR supportedTransforms;
		public VkSurfaceTransformFlagsKHR currentTransform;
		public VkCompositeAlphaFlagsKHR supportedCompositeAlpha;
		public VkImageUsageFlags supportedUsageFlags;
		public VkSurfaceCounterFlagsEXT supportedSurfaceCounters;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDisplayPowerInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDisplayPowerStateEXT powerState;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceEventInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceEventTypeEXT deviceEvent;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDisplayEventInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDisplayEventTypeEXT displayEvent;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSwapchainCounterCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSurfaceCounterFlagsEXT surfaceCounters;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceGroupProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public uint physicalDeviceCount;
		public VkPhysicalDevice physicalDevices_0;
		public VkPhysicalDevice physicalDevices_1;
		public VkPhysicalDevice physicalDevices_2;
		public VkPhysicalDevice physicalDevices_3;
		public VkPhysicalDevice physicalDevices_4;
		public VkPhysicalDevice physicalDevices_5;
		public VkPhysicalDevice physicalDevices_6;
		public VkPhysicalDevice physicalDevices_7;
		public VkPhysicalDevice physicalDevices_8;
		public VkPhysicalDevice physicalDevices_9;
		public VkPhysicalDevice physicalDevices_10;
		public VkPhysicalDevice physicalDevices_11;
		public VkPhysicalDevice physicalDevices_12;
		public VkPhysicalDevice physicalDevices_13;
		public VkPhysicalDevice physicalDevices_14;
		public VkPhysicalDevice physicalDevices_15;
		public VkPhysicalDevice physicalDevices_16;
		public VkPhysicalDevice physicalDevices_17;
		public VkPhysicalDevice physicalDevices_18;
		public VkPhysicalDevice physicalDevices_19;
		public VkPhysicalDevice physicalDevices_20;
		public VkPhysicalDevice physicalDevices_21;
		public VkPhysicalDevice physicalDevices_22;
		public VkPhysicalDevice physicalDevices_23;
		public VkPhysicalDevice physicalDevices_24;
		public VkPhysicalDevice physicalDevices_25;
		public VkPhysicalDevice physicalDevices_26;
		public VkPhysicalDevice physicalDevices_27;
		public VkPhysicalDevice physicalDevices_28;
		public VkPhysicalDevice physicalDevices_29;
		public VkPhysicalDevice physicalDevices_30;
		public VkPhysicalDevice physicalDevices_31;
		public VkBool32 subsetAllocation;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryAllocateFlagsInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkMemoryAllocateFlags flags;
		public uint deviceMask;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBindBufferMemoryInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBuffer buffer;
		public VkDeviceMemory memory;
		public ulong memoryOffset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBindBufferMemoryDeviceGroupInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint deviceIndexCount;
		public uint* pDeviceIndices;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBindImageMemoryInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImage image;
		public VkDeviceMemory memory;
		public ulong memoryOffset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBindImageMemoryDeviceGroupInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint deviceIndexCount;
		public uint* pDeviceIndices;
		public uint splitInstanceBindRegionCount;
		public VkRect2D* pSplitInstanceBindRegions;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceGroupRenderPassBeginInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint deviceMask;
		public uint deviceRenderAreaCount;
		public VkRect2D* pDeviceRenderAreas;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceGroupCommandBufferBeginInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint deviceMask;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceGroupSubmitInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint waitSemaphoreCount;
		public uint* pWaitSemaphoreDeviceIndices;
		public uint commandBufferCount;
		public uint* pCommandBufferDeviceMasks;
		public uint signalSemaphoreCount;
		public uint* pSignalSemaphoreDeviceIndices;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceGroupBindSparseInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint resourceDeviceIndex;
		public uint memoryDeviceIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceGroupPresentCapabilitiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public fixed uint presentMask[(int)VulkanNative.VK_MAX_DEVICE_GROUP_SIZE];
		public VkDeviceGroupPresentModeFlagsKHR modes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageSwapchainCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSwapchainKHR swapchain;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBindImageMemorySwapchainInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSwapchainKHR swapchain;
		public uint imageIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAcquireNextImageInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSwapchainKHR swapchain;
		public ulong timeout;
		public VkSemaphore semaphore;
		public VkFence fence;
		public uint deviceMask;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceGroupPresentInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint swapchainCount;
		public uint* pDeviceMasks;
		public VkDeviceGroupPresentModeFlagsKHR mode;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceGroupDeviceCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint physicalDeviceCount;
		public VkPhysicalDevice* pPhysicalDevices;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceGroupSwapchainCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceGroupPresentModeFlagsKHR modes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorUpdateTemplateEntry
	{
		public uint dstBinding;
		public uint dstArrayElement;
		public uint descriptorCount;
		public VkDescriptorType descriptorType;
		public UIntPtr offset;
		public UIntPtr stride;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorUpdateTemplateCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public uint descriptorUpdateEntryCount;
		public VkDescriptorUpdateTemplateEntry* pDescriptorUpdateEntries;
		public VkDescriptorUpdateTemplateType templateType;
		public VkDescriptorSetLayout descriptorSetLayout;
		public VkPipelineBindPoint pipelineBindPoint;
		public VkPipelineLayout pipelineLayout;
		public uint set;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkXYColorEXT
	{
		public float x;
		public float y;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePresentIdFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 presentId;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPresentIdKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint swapchainCount;
		public ulong* pPresentIds;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePresentId2FeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 presentId2;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPresentId2KHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint swapchainCount;
		public ulong* pPresentIds;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPresentWait2InfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong presentId;
		public ulong timeout;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePresentWaitFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 presentWait;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePresentWait2FeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 presentWait2;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePresentTimingFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 presentTiming;
		public VkBool32 presentAtAbsoluteTime;
		public VkBool32 presentAtRelativeTime;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPresentTimingSurfaceCapabilitiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 presentTimingSupported;
		public VkBool32 presentAtAbsoluteTimeSupported;
		public VkBool32 presentAtRelativeTimeSupported;
		public VkPresentStageFlagsEXT presentStageQueries;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSwapchainTimingPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong refreshDuration;
		public ulong refreshInterval;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSwapchainTimeDomainPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint timeDomainCount;
		public VkTimeDomainKHR* pTimeDomains;
		public ulong* pTimeDomainIds;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPresentStageTimeEXT
	{
		public VkPresentStageFlagsEXT stage;
		public ulong time;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPastPresentationTimingInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPastPresentationTimingFlagsEXT flags;
		public VkSwapchainKHR swapchain;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPastPresentationTimingPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong timingPropertiesCounter;
		public ulong timeDomainsCounter;
		public uint presentationTimingCount;
		public VkPastPresentationTimingEXT* pPresentationTimings;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPastPresentationTimingEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong presentId;
		public ulong targetTime;
		public uint presentStageCount;
		public VkPresentStageTimeEXT* pPresentStages;
		public VkTimeDomainKHR timeDomain;
		public ulong timeDomainId;
		public VkBool32 reportComplete;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPresentTimingsInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint swapchainCount;
		public VkPresentTimingInfoEXT* pTimingInfos;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPresentTimingInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPresentTimingInfoFlagsEXT flags;
		public ulong targetTime;
		public ulong timeDomainId;
		public VkPresentStageFlagsEXT presentStageQueries;
		public VkPresentStageFlagsEXT targetTimeDomainPresentStage;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSwapchainCalibratedTimestampInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSwapchainKHR swapchain;
		public VkPresentStageFlagsEXT presentStage;
		public ulong timeDomainId;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkHdrMetadataEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkXYColorEXT displayPrimaryRed;
		public VkXYColorEXT displayPrimaryGreen;
		public VkXYColorEXT displayPrimaryBlue;
		public VkXYColorEXT whitePoint;
		public float maxLuminance;
		public float minLuminance;
		public float maxContentLightLevel;
		public float maxFrameAverageLightLevel;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkHdrVividDynamicMetadataHUAWEI
	{
		public VkStructureType sType;
		public void* pNext;
		public UIntPtr dynamicMetadataSize;
		public void* pDynamicMetadata;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkHdrSmpteSt209450GOOGLE
	{
		public VkStructureType sType;
		public void* pNext;
		public UIntPtr metadataSize;
		public void* pMetadata;
		public VkHdrSmpteSt209450PowerPreferenceGOOGLE powerPreference;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSurfaceCapabilitiesHdrSmpteSt209450GOOGLE
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 hdrSmpteSt209450Supported;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDisplayNativeHdrSurfaceCapabilitiesAMD
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 localDimmingSupport;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSwapchainDisplayNativeHdrCreateInfoAMD
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 localDimmingEnable;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRefreshCycleDurationGOOGLE
	{
		public ulong refreshDuration;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPastPresentationTimingGOOGLE
	{
		public uint presentID;
		public ulong desiredPresentTime;
		public ulong actualPresentTime;
		public ulong earliestPresentTime;
		public ulong presentMargin;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPresentTimesInfoGOOGLE
	{
		public VkStructureType sType;
		public void* pNext;
		public uint swapchainCount;
		public VkPresentTimeGOOGLE* pTimes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPresentTimeGOOGLE
	{
		public uint presentID;
		public ulong desiredPresentTime;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkIOSSurfaceCreateInfoMVK
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public void* pView;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMacOSSurfaceCreateInfoMVK
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public void* pView;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMetalSurfaceCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public IntPtr pLayer;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkViewportWScalingNV
	{
		public float xcoeff;
		public float ycoeff;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineViewportWScalingStateCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 viewportWScalingEnable;
		public uint viewportCount;
		public VkViewportWScalingNV* pViewportWScalings;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkViewportSwizzleNV
	{
		public VkViewportCoordinateSwizzleNV x;
		public VkViewportCoordinateSwizzleNV y;
		public VkViewportCoordinateSwizzleNV z;
		public VkViewportCoordinateSwizzleNV w;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineViewportSwizzleStateCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public uint viewportCount;
		public VkViewportSwizzleNV* pViewportSwizzles;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDiscardRectanglePropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxDiscardRectangles;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineDiscardRectangleStateCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public VkDiscardRectangleModeEXT discardRectangleMode;
		public uint discardRectangleCount;
		public VkRect2D* pDiscardRectangles;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMultiviewPerViewAttributesPropertiesNVX
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 perViewPositionAllComponents;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkInputAttachmentAspectReference
	{
		public uint subpass;
		public uint inputAttachmentIndex;
		public VkImageAspectFlags aspectMask;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderPassInputAttachmentAspectCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint aspectReferenceCount;
		public VkInputAttachmentAspectReference* pAspectReferences;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceSurfaceInfo2KHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSurfaceKHR surface;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSurfaceCapabilities2KHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSurfaceCapabilitiesKHR surfaceCapabilities;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSurfaceFormat2KHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSurfaceFormatKHR surfaceFormat;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDisplayProperties2KHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDisplayPropertiesKHR displayProperties;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDisplayPlaneProperties2KHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDisplayPlanePropertiesKHR displayPlaneProperties;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDisplayModeProperties2KHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDisplayModePropertiesKHR displayModeProperties;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDisplayModeStereoPropertiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 hdmi3DSupported;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDisplayPlaneInfo2KHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDisplayModeKHR mode;
		public uint planeIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDisplayPlaneCapabilities2KHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDisplayPlaneCapabilitiesKHR capabilities;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSharedPresentSurfaceCapabilitiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageUsageFlags sharedPresentSupportedUsageFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSwapchainFlagsSurfaceCapabilitiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSwapchainCreateFlagsKHR swapchainSupportedFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSharedPresentSurfaceCapabilities2KHR
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong sharedPresentSupportedUsageFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevice16BitStorageFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 storageBuffer16BitAccess;
		public VkBool32 uniformAndStorageBuffer16BitAccess;
		public VkBool32 storagePushConstant16;
		public VkBool32 storageInputOutput16;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceSubgroupProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public uint subgroupSize;
		public VkShaderStageFlags supportedStages;
		public VkSubgroupFeatureFlags supportedOperations;
		public VkBool32 quadOperationsInAllStages;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderSubgroupExtendedTypesFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderSubgroupExtendedTypes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBufferMemoryRequirementsInfo2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBuffer buffer;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceBufferMemoryRequirements
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBufferCreateInfo* pCreateInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageMemoryRequirementsInfo2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImage image;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageSparseMemoryRequirementsInfo2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImage image;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceImageMemoryRequirements
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageCreateInfo* pCreateInfo;
		public VkImageAspectFlags planeAspect;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryRequirements2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkMemoryRequirements memoryRequirements;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSparseImageMemoryRequirements2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSparseImageMemoryRequirements memoryRequirements;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePointClippingProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPointClippingBehavior pointClippingBehavior;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryDedicatedRequirements
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 prefersDedicatedAllocation;
		public VkBool32 requiresDedicatedAllocation;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryDedicatedAllocateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImage image;
		public VkBuffer buffer;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageViewUsageCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageUsageFlags usage;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageViewUsage2CreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong usage;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageViewSlicedCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint sliceOffset;
		public uint sliceCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineTessellationDomainOriginStateCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkTessellationDomainOrigin domainOrigin;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSamplerYcbcrConversionInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSamplerYcbcrConversion conversion;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSamplerYcbcrConversionCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFormat format;
		public VkSamplerYcbcrModelConversion ycbcrModel;
		public VkSamplerYcbcrRange ycbcrRange;
		public VkComponentMapping components;
		public VkChromaLocation xChromaOffset;
		public VkChromaLocation yChromaOffset;
		public VkFilter chromaFilter;
		public VkBool32 forceExplicitReconstruction;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBindImagePlaneMemoryInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageAspectFlags planeAspect;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImagePlaneMemoryRequirementsInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageAspectFlags planeAspect;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceSamplerYcbcrConversionFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 samplerYcbcrConversion;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSamplerYcbcrConversionImageFormatProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public uint combinedImageSamplerDescriptorCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkTextureLODGatherFormatPropertiesAMD
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 supportsTextureGatherLODBiasAMD;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkConditionalRenderingBeginInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBuffer buffer;
		public ulong offset;
		public VkConditionalRenderingFlagsEXT flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkProtectedSubmitInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 protectedSubmit;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceProtectedMemoryFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 protectedMemory;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceProtectedMemoryProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 protectedNoFault;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceQueueInfo2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceQueueCreateFlags flags;
		public uint queueFamilyIndex;
		public uint queueIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineCoverageToColorStateCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public VkBool32 coverageToColorEnable;
		public uint coverageToColorLocation;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceSamplerFilterMinmaxProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 filterMinmaxSingleComponentFormats;
		public VkBool32 filterMinmaxImageComponentMapping;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSampleLocationEXT
	{
		public float x;
		public float y;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSampleLocationsInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSampleCountFlags sampleLocationsPerPixel;
		public VkExtent2D sampleLocationGridSize;
		public uint sampleLocationsCount;
		public VkSampleLocationEXT* pSampleLocations;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAttachmentSampleLocationsEXT
	{
		public uint attachmentIndex;
		public VkSampleLocationsInfoEXT sampleLocationsInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSubpassSampleLocationsEXT
	{
		public uint subpassIndex;
		public VkSampleLocationsInfoEXT sampleLocationsInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderPassSampleLocationsBeginInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint attachmentInitialSampleLocationsCount;
		public VkAttachmentSampleLocationsEXT* pAttachmentInitialSampleLocations;
		public uint postSubpassSampleLocationsCount;
		public VkSubpassSampleLocationsEXT* pPostSubpassSampleLocations;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineSampleLocationsStateCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 sampleLocationsEnable;
		public VkSampleLocationsInfoEXT sampleLocationsInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceSampleLocationsPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSampleCountFlags sampleLocationSampleCounts;
		public VkExtent2D maxSampleLocationGridSize;
		public float sampleLocationCoordinateRange_0;
		public float sampleLocationCoordinateRange_1;
		public uint sampleLocationSubPixelBits;
		public VkBool32 variableSampleLocations;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMultisamplePropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExtent2D maxSampleLocationGridSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSamplerReductionModeCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSamplerReductionMode reductionMode;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceBlendOperationAdvancedFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 advancedBlendCoherentOperations;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMultiDrawFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 multiDraw;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceBlendOperationAdvancedPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint advancedBlendMaxColorAttachments;
		public VkBool32 advancedBlendIndependentBlend;
		public VkBool32 advancedBlendNonPremultipliedSrcColor;
		public VkBool32 advancedBlendNonPremultipliedDstColor;
		public VkBool32 advancedBlendCorrelatedOverlap;
		public VkBool32 advancedBlendAllOperations;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineColorBlendAdvancedStateCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 srcPremultiplied;
		public VkBool32 dstPremultiplied;
		public VkBlendOverlapEXT blendOverlap;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceInlineUniformBlockFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 inlineUniformBlock;
		public VkBool32 descriptorBindingInlineUniformBlockUpdateAfterBind;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceInlineUniformBlockProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxInlineUniformBlockSize;
		public uint maxPerStageDescriptorInlineUniformBlocks;
		public uint maxPerStageDescriptorUpdateAfterBindInlineUniformBlocks;
		public uint maxDescriptorSetInlineUniformBlocks;
		public uint maxDescriptorSetUpdateAfterBindInlineUniformBlocks;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkWriteDescriptorSetInlineUniformBlock
	{
		public VkStructureType sType;
		public void* pNext;
		public uint dataSize;
		public void* pData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorPoolInlineUniformBlockCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxInlineUniformBlockBindings;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineCoverageModulationStateCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public VkCoverageModulationModeNV coverageModulationMode;
		public VkBool32 coverageModulationTableEnable;
		public uint coverageModulationTableCount;
		public float* pCoverageModulationTable;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageFormatListCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint viewFormatCount;
		public VkFormat* pViewFormats;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkValidationCacheCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public UIntPtr initialDataSize;
		public void* pInitialData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkShaderModuleValidationCacheCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkValidationCacheEXT validationCache;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMaintenance3Properties
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxPerSetDescriptors;
		public ulong maxMemoryAllocationSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMaintenance4Features
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 maintenance4;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMaintenance4Properties
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong maxBufferSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMaintenance5Features
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 maintenance5;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMaintenance5Properties
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 earlyFragmentMultisampleCoverageAfterSampleCounting;
		public VkBool32 earlyFragmentSampleMaskTestBeforeSampleCounting;
		public VkBool32 depthStencilSwizzleOneSupport;
		public VkBool32 polygonModePointSize;
		public VkBool32 nonStrictSinglePixelWideLinesUseParallelogram;
		public VkBool32 nonStrictWideLinesUseParallelogram;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMaintenance6Features
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 maintenance6;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMaintenance6Properties
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 blockTexelViewCompatibleMultipleLayers;
		public uint maxCombinedImageSamplerDescriptorCount;
		public VkBool32 fragmentShadingRateClampCombinerInputs;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMaintenance7FeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 maintenance7;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMaintenance7PropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 robustFragmentShadingRateAttachmentAccess;
		public VkBool32 separateDepthStencilAttachmentAccess;
		public uint maxDescriptorSetTotalUniformBuffersDynamic;
		public uint maxDescriptorSetTotalStorageBuffersDynamic;
		public uint maxDescriptorSetTotalBuffersDynamic;
		public uint maxDescriptorSetUpdateAfterBindTotalUniformBuffersDynamic;
		public uint maxDescriptorSetUpdateAfterBindTotalStorageBuffersDynamic;
		public uint maxDescriptorSetUpdateAfterBindTotalBuffersDynamic;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceLayeredApiPropertiesListKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint layeredApiCount;
		public VkPhysicalDeviceLayeredApiPropertiesKHR* pLayeredApis;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceLayeredApiPropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint vendorID;
		public uint deviceID;
		public VkPhysicalDeviceLayeredApiKHR layeredAPI;
		public fixed byte deviceName[(int)VulkanNative.VK_MAX_PHYSICAL_DEVICE_NAME_SIZE];
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceLayeredApiVulkanPropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPhysicalDeviceProperties2 properties;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMaintenance8FeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 maintenance8;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMaintenance9FeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 maintenance9;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMaintenance9PropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 image2DViewOf3DSparse;
		public VkDefaultVertexAttributeValueKHR defaultVertexAttributeValue;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMaintenance11FeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 maintenance11;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMaintenance10PropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 rgba4OpaqueBlackSwizzled;
		public VkBool32 resolveSrgbFormatAppliesTransferFunction;
		public VkBool32 resolveSrgbFormatSupportsTransferFunctionControl;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMaintenance10FeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 maintenance10;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMaintenance12PropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxInputAttachmentIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMaintenance12FeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 maintenance12;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkQueueFamilyOwnershipTransferPropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint optimalImageTransferToQueueFamilies;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkQueueFamilyOptimalImageTransferGranularityPropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExtent3D optimalImageTransferGranularity;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderingAreaInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint viewMask;
		public uint colorAttachmentCount;
		public VkFormat* pColorAttachmentFormats;
		public VkFormat depthAttachmentFormat;
		public VkFormat stencilAttachmentFormat;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorSetLayoutSupport
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 supported;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderDrawParametersFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderDrawParameters;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderFloat16Int8Features
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderFloat16;
		public VkBool32 shaderInt8;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceFloatControlsProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public VkShaderFloatControlsIndependence denormBehaviorIndependence;
		public VkShaderFloatControlsIndependence roundingModeIndependence;
		public VkBool32 shaderSignedZeroInfNanPreserveFloat16;
		public VkBool32 shaderSignedZeroInfNanPreserveFloat32;
		public VkBool32 shaderSignedZeroInfNanPreserveFloat64;
		public VkBool32 shaderDenormPreserveFloat16;
		public VkBool32 shaderDenormPreserveFloat32;
		public VkBool32 shaderDenormPreserveFloat64;
		public VkBool32 shaderDenormFlushToZeroFloat16;
		public VkBool32 shaderDenormFlushToZeroFloat32;
		public VkBool32 shaderDenormFlushToZeroFloat64;
		public VkBool32 shaderRoundingModeRTEFloat16;
		public VkBool32 shaderRoundingModeRTEFloat32;
		public VkBool32 shaderRoundingModeRTEFloat64;
		public VkBool32 shaderRoundingModeRTZFloat16;
		public VkBool32 shaderRoundingModeRTZFloat32;
		public VkBool32 shaderRoundingModeRTZFloat64;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceHostQueryResetFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 hostQueryReset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkNativeBufferUsage2ANDROID
	{
		public ulong consumer;
		public ulong producer;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkNativeBufferANDROID
	{
		public VkStructureType sType;
		public void* pNext;
		public void* handle;
		public int stride;
		public int format;
		public int usage;
		public VkNativeBufferUsage2ANDROID usage2;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSwapchainImageCreateInfoANDROID
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSwapchainImageUsageFlagsANDROID usage;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePresentationPropertiesANDROID
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 sharedImage;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkShaderResourceUsageAMD
	{
		public uint numUsedVgprs;
		public uint numUsedSgprs;
		public uint ldsSizePerLocalWorkGroup;
		public UIntPtr ldsUsageSizeInBytes;
		public UIntPtr scratchMemUsageInBytes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkShaderStatisticsInfoAMD
	{
		public VkShaderStageFlags shaderStageMask;
		public VkShaderResourceUsageAMD resourceUsage;
		public uint numPhysicalVgprs;
		public uint numPhysicalSgprs;
		public uint numAvailableVgprs;
		public uint numAvailableSgprs;
		public uint computeWorkGroupSize_0;
		public uint computeWorkGroupSize_1;
		public uint computeWorkGroupSize_2;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceElapsedTimerQueryFeaturesQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 elapsedTimerQuery;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceQueueGlobalPriorityCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkQueueGlobalPriority globalPriority;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceGlobalPriorityQueryFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 globalPriorityQuery;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkQueueFamilyGlobalPriorityProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public uint priorityCount;
		public VkQueueGlobalPriority priorities_0;
		public VkQueueGlobalPriority priorities_1;
		public VkQueueGlobalPriority priorities_2;
		public VkQueueGlobalPriority priorities_3;
		public VkQueueGlobalPriority priorities_4;
		public VkQueueGlobalPriority priorities_5;
		public VkQueueGlobalPriority priorities_6;
		public VkQueueGlobalPriority priorities_7;
		public VkQueueGlobalPriority priorities_8;
		public VkQueueGlobalPriority priorities_9;
		public VkQueueGlobalPriority priorities_10;
		public VkQueueGlobalPriority priorities_11;
		public VkQueueGlobalPriority priorities_12;
		public VkQueueGlobalPriority priorities_13;
		public VkQueueGlobalPriority priorities_14;
		public VkQueueGlobalPriority priorities_15;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDebugUtilsObjectNameInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkObjectType objectType;
		public ulong objectHandle;
		public byte* pObjectName;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDebugUtilsObjectTagInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkObjectType objectType;
		public ulong objectHandle;
		public ulong tagName;
		public UIntPtr tagSize;
		public void* pTag;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDebugUtilsLabelEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public byte* pLabelName;
		public float color_0;
		public float color_1;
		public float color_2;
		public float color_3;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDebugUtilsMessengerCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public VkDebugUtilsMessageSeverityFlagsEXT messageSeverity;
		public VkDebugUtilsMessageTypeFlagsEXT messageType;
		public IntPtr pfnUserCallback;
		public void* pUserData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDebugUtilsMessengerCallbackDataEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public byte* pMessageIdName;
		public int messageIdNumber;
		public byte* pMessage;
		public uint queueLabelCount;
		public VkDebugUtilsLabelEXT* pQueueLabels;
		public uint cmdBufLabelCount;
		public VkDebugUtilsLabelEXT* pCmdBufLabels;
		public uint objectCount;
		public VkDebugUtilsObjectNameInfoEXT* pObjects;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDeviceMemoryReportFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 deviceMemoryReport;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceDeviceMemoryReportCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public IntPtr pfnUserCallback;
		public void* pUserData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceMemoryReportCallbackDataEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public VkDeviceMemoryReportEventTypeEXT type;
		public ulong memoryObjectId;
		public ulong size;
		public VkObjectType objectType;
		public ulong objectHandle;
		public uint heapIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImportMemoryHostPointerInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExternalMemoryHandleTypeFlags handleType;
		public void* pHostPointer;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryHostPointerPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint memoryTypeBits;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceExternalMemoryHostPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong minImportedHostPointerAlignment;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceConservativeRasterizationPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public float primitiveOverestimationSize;
		public float maxExtraPrimitiveOverestimationSize;
		public float extraPrimitiveOverestimationSizeGranularity;
		public VkBool32 primitiveUnderestimation;
		public VkBool32 conservativePointAndLineRasterization;
		public VkBool32 degenerateTrianglesRasterized;
		public VkBool32 degenerateLinesRasterized;
		public VkBool32 fullyCoveredFragmentShaderInputVariable;
		public VkBool32 conservativeRasterizationPostDepthCoverage;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCalibratedTimestampInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkTimeDomainKHR timeDomain;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderCorePropertiesAMD
	{
		public VkStructureType sType;
		public void* pNext;
		public uint shaderEngineCount;
		public uint shaderArraysPerEngineCount;
		public uint computeUnitsPerShaderArray;
		public uint simdPerComputeUnit;
		public uint wavefrontsPerSimd;
		public uint wavefrontSize;
		public uint sgprsPerSimd;
		public uint minSgprAllocation;
		public uint maxSgprAllocation;
		public uint sgprAllocationGranularity;
		public uint vgprsPerSimd;
		public uint minVgprAllocation;
		public uint maxVgprAllocation;
		public uint vgprAllocationGranularity;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderCoreProperties2AMD
	{
		public VkStructureType sType;
		public void* pNext;
		public VkShaderCorePropertiesFlagsAMD shaderCoreFeatures;
		public uint activeComputeUnitCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineRasterizationConservativeStateCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public VkConservativeRasterizationModeEXT conservativeRasterizationMode;
		public float extraPrimitiveOverestimationSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDescriptorIndexingFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderInputAttachmentArrayDynamicIndexing;
		public VkBool32 shaderUniformTexelBufferArrayDynamicIndexing;
		public VkBool32 shaderStorageTexelBufferArrayDynamicIndexing;
		public VkBool32 shaderUniformBufferArrayNonUniformIndexing;
		public VkBool32 shaderSampledImageArrayNonUniformIndexing;
		public VkBool32 shaderStorageBufferArrayNonUniformIndexing;
		public VkBool32 shaderStorageImageArrayNonUniformIndexing;
		public VkBool32 shaderInputAttachmentArrayNonUniformIndexing;
		public VkBool32 shaderUniformTexelBufferArrayNonUniformIndexing;
		public VkBool32 shaderStorageTexelBufferArrayNonUniformIndexing;
		public VkBool32 descriptorBindingUniformBufferUpdateAfterBind;
		public VkBool32 descriptorBindingSampledImageUpdateAfterBind;
		public VkBool32 descriptorBindingStorageImageUpdateAfterBind;
		public VkBool32 descriptorBindingStorageBufferUpdateAfterBind;
		public VkBool32 descriptorBindingUniformTexelBufferUpdateAfterBind;
		public VkBool32 descriptorBindingStorageTexelBufferUpdateAfterBind;
		public VkBool32 descriptorBindingUpdateUnusedWhilePending;
		public VkBool32 descriptorBindingPartiallyBound;
		public VkBool32 descriptorBindingVariableDescriptorCount;
		public VkBool32 runtimeDescriptorArray;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDescriptorIndexingProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxUpdateAfterBindDescriptorsInAllPools;
		public VkBool32 shaderUniformBufferArrayNonUniformIndexingNative;
		public VkBool32 shaderSampledImageArrayNonUniformIndexingNative;
		public VkBool32 shaderStorageBufferArrayNonUniformIndexingNative;
		public VkBool32 shaderStorageImageArrayNonUniformIndexingNative;
		public VkBool32 shaderInputAttachmentArrayNonUniformIndexingNative;
		public VkBool32 robustBufferAccessUpdateAfterBind;
		public VkBool32 quadDivergentImplicitLod;
		public uint maxPerStageDescriptorUpdateAfterBindSamplers;
		public uint maxPerStageDescriptorUpdateAfterBindUniformBuffers;
		public uint maxPerStageDescriptorUpdateAfterBindStorageBuffers;
		public uint maxPerStageDescriptorUpdateAfterBindSampledImages;
		public uint maxPerStageDescriptorUpdateAfterBindStorageImages;
		public uint maxPerStageDescriptorUpdateAfterBindInputAttachments;
		public uint maxPerStageUpdateAfterBindResources;
		public uint maxDescriptorSetUpdateAfterBindSamplers;
		public uint maxDescriptorSetUpdateAfterBindUniformBuffers;
		public uint maxDescriptorSetUpdateAfterBindUniformBuffersDynamic;
		public uint maxDescriptorSetUpdateAfterBindStorageBuffers;
		public uint maxDescriptorSetUpdateAfterBindStorageBuffersDynamic;
		public uint maxDescriptorSetUpdateAfterBindSampledImages;
		public uint maxDescriptorSetUpdateAfterBindStorageImages;
		public uint maxDescriptorSetUpdateAfterBindInputAttachments;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorSetLayoutBindingFlagsCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint bindingCount;
		public VkDescriptorBindingFlags* pBindingFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorSetVariableDescriptorCountAllocateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint descriptorSetCount;
		public uint* pDescriptorCounts;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorSetVariableDescriptorCountLayoutSupport
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxVariableDescriptorCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAttachmentDescription2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkAttachmentDescriptionFlags flags;
		public VkFormat format;
		public VkSampleCountFlags samples;
		public VkAttachmentLoadOp loadOp;
		public VkAttachmentStoreOp storeOp;
		public VkAttachmentLoadOp stencilLoadOp;
		public VkAttachmentStoreOp stencilStoreOp;
		public VkImageLayout initialLayout;
		public VkImageLayout finalLayout;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAttachmentReference2
	{
		public VkStructureType sType;
		public void* pNext;
		public uint attachment;
		public VkImageLayout layout;
		public VkImageAspectFlags aspectMask;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSubpassDescription2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSubpassDescriptionFlags flags;
		public VkPipelineBindPoint pipelineBindPoint;
		public uint viewMask;
		public uint inputAttachmentCount;
		public VkAttachmentReference2* pInputAttachments;
		public uint colorAttachmentCount;
		public VkAttachmentReference2* pColorAttachments;
		public VkAttachmentReference2* pResolveAttachments;
		public VkAttachmentReference2* pDepthStencilAttachment;
		public uint preserveAttachmentCount;
		public uint* pPreserveAttachments;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSubpassDependency2
	{
		public VkStructureType sType;
		public void* pNext;
		public uint srcSubpass;
		public uint dstSubpass;
		public VkPipelineStageFlags srcStageMask;
		public VkPipelineStageFlags dstStageMask;
		public VkAccessFlags srcAccessMask;
		public VkAccessFlags dstAccessMask;
		public VkDependencyFlags dependencyFlags;
		public int viewOffset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderPassCreateInfo2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkRenderPassCreateFlags flags;
		public uint attachmentCount;
		public VkAttachmentDescription2* pAttachments;
		public uint subpassCount;
		public VkSubpassDescription2* pSubpasses;
		public uint dependencyCount;
		public VkSubpassDependency2* pDependencies;
		public uint correlatedViewMaskCount;
		public uint* pCorrelatedViewMasks;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSubpassBeginInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSubpassContents contents;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSubpassEndInfo
	{
		public VkStructureType sType;
		public void* pNext;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceTimelineSemaphoreFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 timelineSemaphore;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceTimelineSemaphoreProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong maxTimelineSemaphoreValueDifference;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSemaphoreTypeCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSemaphoreType semaphoreType;
		public ulong initialValue;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkTimelineSemaphoreSubmitInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint waitSemaphoreValueCount;
		public ulong* pWaitSemaphoreValues;
		public uint signalSemaphoreValueCount;
		public ulong* pSignalSemaphoreValues;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSemaphoreWaitInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSemaphoreWaitFlags flags;
		public uint semaphoreCount;
		public VkSemaphore* pSemaphores;
		public ulong* pValues;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSemaphoreSignalInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSemaphore semaphore;
		public ulong value;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVertexInputBindingDivisorDescription
	{
		public uint binding;
		public uint divisor;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineVertexInputDivisorStateCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint vertexBindingDivisorCount;
		public VkVertexInputBindingDivisorDescription* pVertexBindingDivisors;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVertexAttributeDivisorPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxVertexAttribDivisor;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVertexAttributeDivisorProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxVertexAttribDivisor;
		public VkBool32 supportsNonZeroFirstInstance;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePCIBusInfoPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint pciDomain;
		public uint pciBus;
		public uint pciDevice;
		public uint pciFunction;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImportAndroidHardwareBufferInfoANDROID
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr buffer;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAndroidHardwareBufferUsageANDROID
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong androidHardwareBufferUsage;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAndroidHardwareBufferPropertiesANDROID
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong allocationSize;
		public uint memoryTypeBits;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryGetAndroidHardwareBufferInfoANDROID
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceMemory memory;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAndroidHardwareBufferFormatPropertiesANDROID
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFormat format;
		public ulong externalFormat;
		public VkFormatFeatureFlags formatFeatures;
		public VkComponentMapping samplerYcbcrConversionComponents;
		public VkSamplerYcbcrModelConversion suggestedYcbcrModel;
		public VkSamplerYcbcrRange suggestedYcbcrRange;
		public VkChromaLocation suggestedXChromaOffset;
		public VkChromaLocation suggestedYChromaOffset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCommandBufferInheritanceConditionalRenderingInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 conditionalRenderingEnable;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExternalFormatANDROID
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong externalFormat;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevice8BitStorageFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 storageBuffer8BitAccess;
		public VkBool32 uniformAndStorageBuffer8BitAccess;
		public VkBool32 storagePushConstant8;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceConditionalRenderingFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 conditionalRendering;
		public VkBool32 inheritedConditionalRendering;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVulkanMemoryModelFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 vulkanMemoryModel;
		public VkBool32 vulkanMemoryModelDeviceScope;
		public VkBool32 vulkanMemoryModelAvailabilityVisibilityChains;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderAtomicInt64Features
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderBufferInt64Atomics;
		public VkBool32 shaderSharedInt64Atomics;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderAtomicFloatFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderBufferFloat32Atomics;
		public VkBool32 shaderBufferFloat32AtomicAdd;
		public VkBool32 shaderBufferFloat64Atomics;
		public VkBool32 shaderBufferFloat64AtomicAdd;
		public VkBool32 shaderSharedFloat32Atomics;
		public VkBool32 shaderSharedFloat32AtomicAdd;
		public VkBool32 shaderSharedFloat64Atomics;
		public VkBool32 shaderSharedFloat64AtomicAdd;
		public VkBool32 shaderImageFloat32Atomics;
		public VkBool32 shaderImageFloat32AtomicAdd;
		public VkBool32 sparseImageFloat32Atomics;
		public VkBool32 sparseImageFloat32AtomicAdd;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderAtomicFloat2FeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderBufferFloat16Atomics;
		public VkBool32 shaderBufferFloat16AtomicAdd;
		public VkBool32 shaderBufferFloat16AtomicMinMax;
		public VkBool32 shaderBufferFloat32AtomicMinMax;
		public VkBool32 shaderBufferFloat64AtomicMinMax;
		public VkBool32 shaderSharedFloat16Atomics;
		public VkBool32 shaderSharedFloat16AtomicAdd;
		public VkBool32 shaderSharedFloat16AtomicMinMax;
		public VkBool32 shaderSharedFloat32AtomicMinMax;
		public VkBool32 shaderSharedFloat64AtomicMinMax;
		public VkBool32 shaderImageFloat32AtomicMinMax;
		public VkBool32 sparseImageFloat32AtomicMinMax;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVertexAttributeDivisorFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 vertexAttributeInstanceRateDivisor;
		public VkBool32 vertexAttributeInstanceRateZeroDivisor;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkQueueFamilyCheckpointPropertiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipelineStageFlags checkpointExecutionStageMask;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCheckpointDataNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipelineStageFlags stage;
		public void* pCheckpointMarker;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDepthStencilResolveProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public VkResolveModeFlags supportedDepthResolveModes;
		public VkResolveModeFlags supportedStencilResolveModes;
		public VkBool32 independentResolveNone;
		public VkBool32 independentResolve;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSubpassDescriptionDepthStencilResolve
	{
		public VkStructureType sType;
		public void* pNext;
		public VkResolveModeFlags depthResolveMode;
		public VkResolveModeFlags stencilResolveMode;
		public VkAttachmentReference2* pDepthStencilResolveAttachment;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageViewASTCDecodeModeEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFormat decodeMode;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceASTCDecodeFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 decodeModeSharedExponent;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceTransformFeedbackFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 transformFeedback;
		public VkBool32 geometryStreams;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceTransformFeedbackPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxTransformFeedbackStreams;
		public uint maxTransformFeedbackBuffers;
		public ulong maxTransformFeedbackBufferSize;
		public uint maxTransformFeedbackStreamDataSize;
		public uint maxTransformFeedbackBufferDataSize;
		public uint maxTransformFeedbackBufferDataStride;
		public VkBool32 transformFeedbackQueries;
		public VkBool32 transformFeedbackStreamsLinesTriangles;
		public VkBool32 transformFeedbackRasterizationStreamSelect;
		public VkBool32 transformFeedbackDraw;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineRasterizationStateStreamCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public uint rasterizationStream;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceRepresentativeFragmentTestFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 representativeFragmentTest;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineRepresentativeFragmentTestStateCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 representativeFragmentTestEnable;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceExclusiveScissorFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 exclusiveScissor;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineViewportExclusiveScissorStateCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint exclusiveScissorCount;
		public VkRect2D* pExclusiveScissors;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCornerSampledImageFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 cornerSampledImage;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceComputeShaderDerivativesFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 computeDerivativeGroupQuads;
		public VkBool32 computeDerivativeGroupLinear;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceComputeShaderDerivativesPropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 meshAndTaskShaderDerivatives;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderImageFootprintFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 imageFootprint;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDedicatedAllocationImageAliasingFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 dedicatedAllocationImageAliasing;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCopyMemoryIndirectFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 indirectMemoryCopy;
		public VkBool32 indirectMemoryToImageCopy;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCopyMemoryIndirectFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 indirectCopy;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCopyMemoryIndirectPropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkQueueFlags supportedQueues;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMemoryDecompressionFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 memoryDecompression;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMemoryDecompressionPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong decompressionMethods;
		public ulong maxDecompressionIndirectCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkShadingRatePaletteNV
	{
		public uint shadingRatePaletteEntryCount;
		public VkShadingRatePaletteEntryNV* pShadingRatePaletteEntries;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineViewportShadingRateImageStateCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shadingRateImageEnable;
		public uint viewportCount;
		public VkShadingRatePaletteNV* pShadingRatePalettes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShadingRateImageFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shadingRateImage;
		public VkBool32 shadingRateCoarseSampleOrder;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShadingRateImagePropertiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExtent2D shadingRateTexelSize;
		public uint shadingRatePaletteSize;
		public uint shadingRateMaxCoarseSamples;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceInvocationMaskFeaturesHUAWEI
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 invocationMask;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCoarseSampleLocationNV
	{
		public uint pixelX;
		public uint pixelY;
		public uint sample;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCoarseSampleOrderCustomNV
	{
		public VkShadingRatePaletteEntryNV shadingRate;
		public uint sampleCount;
		public uint sampleLocationCount;
		public VkCoarseSampleLocationNV* pSampleLocations;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineViewportCoarseSampleOrderStateCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkCoarseSampleOrderTypeNV sampleOrderType;
		public uint customSampleOrderCount;
		public VkCoarseSampleOrderCustomNV* pCustomSampleOrders;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMeshShaderFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 taskShader;
		public VkBool32 meshShader;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMeshShaderPropertiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxDrawMeshTasksCount;
		public uint maxTaskWorkGroupInvocations;
		public uint maxTaskWorkGroupSize_0;
		public uint maxTaskWorkGroupSize_1;
		public uint maxTaskWorkGroupSize_2;
		public uint maxTaskTotalMemorySize;
		public uint maxTaskOutputCount;
		public uint maxMeshWorkGroupInvocations;
		public uint maxMeshWorkGroupSize_0;
		public uint maxMeshWorkGroupSize_1;
		public uint maxMeshWorkGroupSize_2;
		public uint maxMeshTotalMemorySize;
		public uint maxMeshOutputVertices;
		public uint maxMeshOutputPrimitives;
		public uint maxMeshMultiviewViewCount;
		public uint meshOutputPerVertexGranularity;
		public uint meshOutputPerPrimitiveGranularity;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDrawMeshTasksIndirectCommandNV
	{
		public uint taskCount;
		public uint firstTask;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMeshShaderFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 taskShader;
		public VkBool32 meshShader;
		public VkBool32 multiviewMeshShader;
		public VkBool32 primitiveFragmentShadingRateMeshShader;
		public VkBool32 meshShaderQueries;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMeshShaderPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxTaskWorkGroupTotalCount;
		public uint maxTaskWorkGroupCount_0;
		public uint maxTaskWorkGroupCount_1;
		public uint maxTaskWorkGroupCount_2;
		public uint maxTaskWorkGroupInvocations;
		public uint maxTaskWorkGroupSize_0;
		public uint maxTaskWorkGroupSize_1;
		public uint maxTaskWorkGroupSize_2;
		public uint maxTaskPayloadSize;
		public uint maxTaskSharedMemorySize;
		public uint maxTaskPayloadAndSharedMemorySize;
		public uint maxMeshWorkGroupTotalCount;
		public uint maxMeshWorkGroupCount_0;
		public uint maxMeshWorkGroupCount_1;
		public uint maxMeshWorkGroupCount_2;
		public uint maxMeshWorkGroupInvocations;
		public uint maxMeshWorkGroupSize_0;
		public uint maxMeshWorkGroupSize_1;
		public uint maxMeshWorkGroupSize_2;
		public uint maxMeshSharedMemorySize;
		public uint maxMeshPayloadAndSharedMemorySize;
		public uint maxMeshOutputMemorySize;
		public uint maxMeshPayloadAndOutputMemorySize;
		public uint maxMeshOutputComponents;
		public uint maxMeshOutputVertices;
		public uint maxMeshOutputPrimitives;
		public uint maxMeshOutputLayers;
		public uint maxMeshMultiviewViewCount;
		public uint meshOutputPerVertexGranularity;
		public uint meshOutputPerPrimitiveGranularity;
		public uint maxPreferredTaskWorkGroupInvocations;
		public uint maxPreferredMeshWorkGroupInvocations;
		public VkBool32 prefersLocalInvocationVertexOutput;
		public VkBool32 prefersLocalInvocationPrimitiveOutput;
		public VkBool32 prefersCompactVertexOutput;
		public VkBool32 prefersCompactPrimitiveOutput;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDrawMeshTasksIndirectCommandEXT
	{
		public uint groupCountX;
		public uint groupCountY;
		public uint groupCountZ;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRayTracingShaderGroupCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkRayTracingShaderGroupTypeKHR type;
		public uint generalShader;
		public uint closestHitShader;
		public uint anyHitShader;
		public uint intersectionShader;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRayTracingShaderGroupCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkRayTracingShaderGroupTypeKHR type;
		public uint generalShader;
		public uint closestHitShader;
		public uint anyHitShader;
		public uint intersectionShader;
		public void* pShaderGroupCaptureReplayHandle;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRayTracingPipelineCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipelineCreateFlags flags;
		public uint stageCount;
		public VkPipelineShaderStageCreateInfo* pStages;
		public uint groupCount;
		public VkRayTracingShaderGroupCreateInfoNV* pGroups;
		public uint maxRecursionDepth;
		public VkPipelineLayout layout;
		public VkPipeline basePipelineHandle;
		public int basePipelineIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRayTracingPipelineCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipelineCreateFlags flags;
		public uint stageCount;
		public VkPipelineShaderStageCreateInfo* pStages;
		public uint groupCount;
		public VkRayTracingShaderGroupCreateInfoKHR* pGroups;
		public uint maxPipelineRayRecursionDepth;
		public VkPipelineLibraryCreateInfoKHR* pLibraryInfo;
		public VkRayTracingPipelineInterfaceCreateInfoKHR* pLibraryInterface;
		public VkPipelineDynamicStateCreateInfo* pDynamicState;
		public VkPipelineLayout layout;
		public VkPipeline basePipelineHandle;
		public int basePipelineIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkGeometryTrianglesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBuffer vertexData;
		public ulong vertexOffset;
		public uint vertexCount;
		public ulong vertexStride;
		public VkFormat vertexFormat;
		public VkBuffer indexData;
		public ulong indexOffset;
		public uint indexCount;
		public VkIndexType indexType;
		public VkBuffer transformData;
		public ulong transformOffset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkGeometryAABBNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBuffer aabbData;
		public uint numAABBs;
		public uint stride;
		public ulong offset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkGeometryDataNV
	{
		public VkGeometryTrianglesNV triangles;
		public VkGeometryAABBNV aabbs;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkGeometryNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkGeometryTypeKHR geometryType;
		public VkGeometryDataNV geometry;
		public VkGeometryFlagsKHR flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAccelerationStructureInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkAccelerationStructureTypeKHR type;
		public VkBuildAccelerationStructureFlagsKHR flags;
		public uint instanceCount;
		public uint geometryCount;
		public VkGeometryNV* pGeometries;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAccelerationStructureCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong compactedSize;
		public VkAccelerationStructureInfoNV info;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBindAccelerationStructureMemoryInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkAccelerationStructureNV accelerationStructure;
		public VkDeviceMemory memory;
		public ulong memoryOffset;
		public uint deviceIndexCount;
		public uint* pDeviceIndices;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkWriteDescriptorSetAccelerationStructureKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint accelerationStructureCount;
		public VkAccelerationStructureKHR* pAccelerationStructures;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkWriteDescriptorSetAccelerationStructureNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint accelerationStructureCount;
		public VkAccelerationStructureNV* pAccelerationStructures;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAccelerationStructureMemoryRequirementsInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkAccelerationStructureMemoryRequirementsTypeNV type;
		public VkAccelerationStructureNV accelerationStructure;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceAccelerationStructureFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 accelerationStructure;
		public VkBool32 accelerationStructureCaptureReplay;
		public VkBool32 accelerationStructureIndirectBuild;
		public VkBool32 accelerationStructureHostCommands;
		public VkBool32 descriptorBindingAccelerationStructureUpdateAfterBind;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceRayTracingPipelineFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 rayTracingPipeline;
		public VkBool32 rayTracingPipelineShaderGroupHandleCaptureReplay;
		public VkBool32 rayTracingPipelineShaderGroupHandleCaptureReplayMixed;
		public VkBool32 rayTracingPipelineTraceRaysIndirect;
		public VkBool32 rayTraversalPrimitiveCulling;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceRayQueryFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 rayQuery;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceAccelerationStructurePropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong maxGeometryCount;
		public ulong maxInstanceCount;
		public ulong maxPrimitiveCount;
		public uint maxPerStageDescriptorAccelerationStructures;
		public uint maxPerStageDescriptorUpdateAfterBindAccelerationStructures;
		public uint maxDescriptorSetAccelerationStructures;
		public uint maxDescriptorSetUpdateAfterBindAccelerationStructures;
		public uint minAccelerationStructureScratchOffsetAlignment;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceRayTracingPipelinePropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint shaderGroupHandleSize;
		public uint maxRayRecursionDepth;
		public uint maxShaderGroupStride;
		public uint shaderGroupBaseAlignment;
		public uint shaderGroupHandleCaptureReplaySize;
		public uint maxRayDispatchInvocationCount;
		public uint shaderGroupHandleAlignment;
		public uint maxRayHitAttributeSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceRayTracingPropertiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint shaderGroupHandleSize;
		public uint maxRecursionDepth;
		public uint maxShaderGroupStride;
		public uint shaderGroupBaseAlignment;
		public ulong maxGeometryCount;
		public ulong maxInstanceCount;
		public ulong maxTriangleCount;
		public uint maxDescriptorSetAccelerationStructures;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkStridedDeviceAddressRegionKHR
	{
		public ulong deviceAddress;
		public ulong stride;
		public ulong size;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkTraceRaysIndirectCommandKHR
	{
		public uint width;
		public uint height;
		public uint depth;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkTraceRaysIndirectCommand2KHR
	{
		public ulong raygenShaderRecordAddress;
		public ulong raygenShaderRecordSize;
		public ulong missShaderBindingTableAddress;
		public ulong missShaderBindingTableSize;
		public ulong missShaderBindingTableStride;
		public ulong hitShaderBindingTableAddress;
		public ulong hitShaderBindingTableSize;
		public ulong hitShaderBindingTableStride;
		public ulong callableShaderBindingTableAddress;
		public ulong callableShaderBindingTableSize;
		public ulong callableShaderBindingTableStride;
		public uint width;
		public uint height;
		public uint depth;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceRayTracingMaintenance1FeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 rayTracingMaintenance1;
		public VkBool32 rayTracingPipelineTraceRaysIndirect2;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDrmFormatModifierPropertiesListEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint drmFormatModifierCount;
		public VkDrmFormatModifierPropertiesEXT* pDrmFormatModifierProperties;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDrmFormatModifierPropertiesEXT
	{
		public ulong drmFormatModifier;
		public uint drmFormatModifierPlaneCount;
		public VkFormatFeatureFlags drmFormatModifierTilingFeatures;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceImageDrmFormatModifierInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong drmFormatModifier;
		public VkSharingMode sharingMode;
		public uint queueFamilyIndexCount;
		public uint* pQueueFamilyIndices;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageDrmFormatModifierListCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint drmFormatModifierCount;
		public ulong* pDrmFormatModifiers;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageDrmFormatModifierExplicitCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong drmFormatModifier;
		public uint drmFormatModifierPlaneCount;
		public VkSubresourceLayout* pPlaneLayouts;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageDrmFormatModifierPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong drmFormatModifier;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageStencilUsageCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageUsageFlags stencilUsage;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageStencilUsage2CreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong stencilUsage;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceMemoryOverallocationCreateInfoAMD
	{
		public VkStructureType sType;
		public void* pNext;
		public VkMemoryOverallocationBehaviorAMD overallocationBehavior;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceFragmentDensityMapFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 fragmentDensityMap;
		public VkBool32 fragmentDensityMapDynamic;
		public VkBool32 fragmentDensityMapNonSubsampledImages;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceFragmentDensityMap2FeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 fragmentDensityMapDeferred;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceFragmentDensityMapOffsetFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 fragmentDensityMapOffset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceFragmentDensityMapPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExtent2D minFragmentDensityTexelSize;
		public VkExtent2D maxFragmentDensityTexelSize;
		public VkBool32 fragmentDensityInvocations;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceFragmentDensityMap2PropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 subsampledLoads;
		public VkBool32 subsampledCoarseReconstructionEarlyAccess;
		public uint maxSubsampledArrayLayers;
		public uint maxDescriptorSetSubsampledSamplers;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceFragmentDensityMapOffsetPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExtent2D fragmentDensityOffsetGranularity;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderPassFragmentDensityMapCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkAttachmentReference fragmentDensityMapAttachment;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderPassFragmentDensityMapOffsetEndInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint fragmentDensityOffsetCount;
		public VkOffset2D* pFragmentDensityOffsets;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceScalarBlockLayoutFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 scalarBlockLayout;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSurfaceProtectedCapabilitiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 supportsProtected;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceUniformBufferStandardLayoutFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 uniformBufferStandardLayout;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDepthClipEnableFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 depthClipEnable;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineRasterizationDepthClipStateCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public VkBool32 depthClipEnable;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMemoryBudgetPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public fixed ulong heapBudget[(int)VulkanNative.VK_MAX_MEMORY_HEAPS];
		public fixed ulong heapUsage[(int)VulkanNative.VK_MAX_MEMORY_HEAPS];
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMemoryPriorityFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 memoryPriority;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryPriorityAllocateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public float priority;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePageableDeviceLocalMemoryFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 pageableDeviceLocalMemory;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceBufferDeviceAddressFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 bufferDeviceAddress;
		public VkBool32 bufferDeviceAddressCaptureReplay;
		public VkBool32 bufferDeviceAddressMultiDevice;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceBufferDeviceAddressFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 bufferDeviceAddress;
		public VkBool32 bufferDeviceAddressCaptureReplay;
		public VkBool32 bufferDeviceAddressMultiDevice;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBufferDeviceAddressInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBuffer buffer;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBufferOpaqueCaptureAddressCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong opaqueCaptureAddress;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBufferDeviceAddressCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong deviceAddress;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceImageViewImageFormatInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageViewType imageViewType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkFilterCubicImageViewImageFormatPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 filterCubic;
		public VkBool32 filterCubicMinmax;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceImagelessFramebufferFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 imagelessFramebuffer;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkFramebufferAttachmentsCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint attachmentImageInfoCount;
		public VkFramebufferAttachmentImageInfo* pAttachmentImageInfos;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkFramebufferAttachmentImageInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageCreateFlags flags;
		public VkImageUsageFlags usage;
		public uint width;
		public uint height;
		public uint layerCount;
		public uint viewFormatCount;
		public VkFormat* pViewFormats;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderPassAttachmentBeginInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint attachmentCount;
		public VkImageView* pAttachments;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceTextureCompressionASTCHDRFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 textureCompressionASTC_HDR;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCooperativeMatrixFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 cooperativeMatrix;
		public VkBool32 cooperativeMatrixRobustBufferAccess;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCooperativeMatrixPropertiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkShaderStageFlags cooperativeMatrixSupportedStages;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCooperativeMatrixPropertiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint MSize;
		public uint NSize;
		public uint KSize;
		public VkComponentTypeKHR AType;
		public VkComponentTypeKHR BType;
		public VkComponentTypeKHR CType;
		public VkComponentTypeKHR DType;
		public VkScopeKHR scope;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceYcbcrImageArraysFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 ycbcrImageArrays;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceYcbcrImageMipmapsFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 ycbcrImageMipmaps;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkYcbcrImageMipmapsImageFormatPropertiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 multiLevelViews;
		public VkBool32 multiLevelYcbcrConversion;
		public VkBool32 preciseLevelDimensions;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageViewHandleInfoNVX
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageView imageView;
		public VkDescriptorType descriptorType;
		public VkSampler sampler;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageViewAddressPropertiesNVX
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong deviceAddress;
		public ulong size;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPresentFrameTokenGGP
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr frameToken;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineCreationFeedback
	{
		public VkPipelineCreationFeedbackFlags flags;
		public ulong duration;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineCreationFeedbackCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipelineCreationFeedback* pPipelineCreationFeedback;
		public uint pipelineStageCreationFeedbackCount;
		public VkPipelineCreationFeedback* pPipelineStageCreationFeedbacks;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSurfaceFullScreenExclusiveInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFullScreenExclusiveEXT fullScreenExclusive;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSurfaceFullScreenExclusiveWin32InfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr hmonitor;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSurfaceCapabilitiesFullScreenExclusiveEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 fullScreenExclusiveSupported;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePresentBarrierFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 presentBarrier;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSurfaceCapabilitiesPresentBarrierNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 presentBarrierSupported;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSwapchainPresentBarrierCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 presentBarrierEnable;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePerformanceQueryFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 performanceCounterQueryPools;
		public VkBool32 performanceCounterMultipleQueryPools;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePerformanceQueryPropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 allowCommandBufferQueryCopies;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPerformanceCounterKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPerformanceCounterUnitKHR unit;
		public VkPerformanceCounterScopeKHR scope;
		public VkPerformanceCounterStorageKHR storage;
		public fixed byte uuid[(int)VulkanNative.VK_UUID_SIZE];
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPerformanceCounterDescriptionKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPerformanceCounterDescriptionFlagsKHR flags;
		public fixed byte name[(int)VulkanNative.VK_MAX_DESCRIPTION_SIZE];
		public fixed byte category[(int)VulkanNative.VK_MAX_DESCRIPTION_SIZE];
		public fixed byte description[(int)VulkanNative.VK_MAX_DESCRIPTION_SIZE];
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkQueryPoolPerformanceCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint queueFamilyIndex;
		public uint counterIndexCount;
		public uint* pCounterIndices;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAcquireProfilingLockInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkAcquireProfilingLockFlagsKHR flags;
		public ulong timeout;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPerformanceQuerySubmitInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint counterPassIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPerformanceQueryReservationInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxPerformanceQueriesPerPool;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkHeadlessSurfaceCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCoverageReductionModeFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 coverageReductionMode;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineCoverageReductionStateCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public VkCoverageReductionModeNV coverageReductionMode;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkFramebufferMixedSamplesCombinationNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkCoverageReductionModeNV coverageReductionMode;
		public VkSampleCountFlags rasterizationSamples;
		public VkSampleCountFlags depthStencilSamples;
		public VkSampleCountFlags colorSamples;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderIntegerFunctions2FeaturesINTEL
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderIntegerFunctions2;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPerformanceValueINTEL
	{
		public VkPerformanceValueTypeINTEL type;
		public VkPerformanceValueDataINTEL data;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkInitializePerformanceApiInfoINTEL
	{
		public VkStructureType sType;
		public void* pNext;
		public void* pUserData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkQueryPoolPerformanceQueryCreateInfoINTEL
	{
		public VkStructureType sType;
		public void* pNext;
		public VkQueryPoolSamplingModeINTEL performanceCountersSampling;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPerformanceMarkerInfoINTEL
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong marker;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPerformanceStreamMarkerInfoINTEL
	{
		public VkStructureType sType;
		public void* pNext;
		public uint marker;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPerformanceOverrideInfoINTEL
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPerformanceOverrideTypeINTEL type;
		public VkBool32 enable;
		public ulong parameter;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPerformanceConfigurationAcquireInfoINTEL
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPerformanceConfigurationTypeINTEL type;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderClockFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderSubgroupClock;
		public VkBool32 shaderDeviceClock;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceIndexTypeUint8Features
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 indexTypeUint8;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderSMBuiltinsPropertiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint shaderSMCount;
		public uint shaderWarpsPerSM;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderSMBuiltinsFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderSMBuiltins;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceFragmentShaderInterlockFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 fragmentShaderSampleInterlock;
		public VkBool32 fragmentShaderPixelInterlock;
		public VkBool32 fragmentShaderShadingRateInterlock;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceSeparateDepthStencilLayoutsFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 separateDepthStencilLayouts;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAttachmentReferenceStencilLayout
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageLayout stencilLayout;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePrimitiveTopologyListRestartFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 primitiveTopologyListRestart;
		public VkBool32 primitiveTopologyPatchListRestart;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAttachmentDescriptionStencilLayout
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageLayout stencilInitialLayout;
		public VkImageLayout stencilFinalLayout;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePipelineExecutablePropertiesFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 pipelineExecutableInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipeline pipeline;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineExecutablePropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkShaderStageFlags stages;
		public fixed byte name[(int)VulkanNative.VK_MAX_DESCRIPTION_SIZE];
		public fixed byte description[(int)VulkanNative.VK_MAX_DESCRIPTION_SIZE];
		public uint subgroupSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineExecutableInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipeline pipeline;
		public uint executableIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineExecutableStatisticKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public fixed byte name[(int)VulkanNative.VK_MAX_DESCRIPTION_SIZE];
		public fixed byte description[(int)VulkanNative.VK_MAX_DESCRIPTION_SIZE];
		public VkPipelineExecutableStatisticFormatKHR format;
		public VkPipelineExecutableStatisticValueKHR value;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineExecutableInternalRepresentationKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public fixed byte name[(int)VulkanNative.VK_MAX_DESCRIPTION_SIZE];
		public fixed byte description[(int)VulkanNative.VK_MAX_DESCRIPTION_SIZE];
		public VkBool32 isText;
		public UIntPtr dataSize;
		public void* pData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderDemoteToHelperInvocationFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderDemoteToHelperInvocation;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceTexelBufferAlignmentFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 texelBufferAlignment;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceTexelBufferAlignmentProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong storageTexelBufferOffsetAlignmentBytes;
		public VkBool32 storageTexelBufferOffsetSingleTexelAlignment;
		public ulong uniformTexelBufferOffsetAlignmentBytes;
		public VkBool32 uniformTexelBufferOffsetSingleTexelAlignment;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceSubgroupSizeControlFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 subgroupSizeControl;
		public VkBool32 computeFullSubgroups;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceSubgroupSizeControlProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public uint minSubgroupSize;
		public uint maxSubgroupSize;
		public uint maxComputeWorkgroupSubgroups;
		public VkShaderStageFlags requiredSubgroupSizeStages;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineShaderStageRequiredSubgroupSizeCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint requiredSubgroupSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSubpassShadingPipelineCreateInfoHUAWEI
	{
		public VkStructureType sType;
		public void* pNext;
		public VkRenderPass renderPass;
		public uint subpass;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceSubpassShadingPropertiesHUAWEI
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxSubpassShadingWorkgroupSizeAspectRatio;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceClusterCullingShaderPropertiesHUAWEI
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxWorkGroupCount_0;
		public uint maxWorkGroupCount_1;
		public uint maxWorkGroupCount_2;
		public uint maxWorkGroupSize_0;
		public uint maxWorkGroupSize_1;
		public uint maxWorkGroupSize_2;
		public uint maxOutputClusterCount;
		public ulong indirectBufferOffsetAlignment;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryOpaqueCaptureAddressAllocateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong opaqueCaptureAddress;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceMemoryOpaqueCaptureAddressInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceMemory memory;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceLineRasterizationFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 rectangularLines;
		public VkBool32 bresenhamLines;
		public VkBool32 smoothLines;
		public VkBool32 stippledRectangularLines;
		public VkBool32 stippledBresenhamLines;
		public VkBool32 stippledSmoothLines;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceLineRasterizationProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public uint lineSubPixelPrecisionBits;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineRasterizationLineStateCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkLineRasterizationMode lineRasterizationMode;
		public VkBool32 stippledLineEnable;
		public uint lineStippleFactor;
		public ushort lineStipplePattern;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePipelineCreationCacheControlFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 pipelineCreationCacheControl;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVulkan11Features
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 storageBuffer16BitAccess;
		public VkBool32 uniformAndStorageBuffer16BitAccess;
		public VkBool32 storagePushConstant16;
		public VkBool32 storageInputOutput16;
		public VkBool32 multiview;
		public VkBool32 multiviewGeometryShader;
		public VkBool32 multiviewTessellationShader;
		public VkBool32 variablePointersStorageBuffer;
		public VkBool32 variablePointers;
		public VkBool32 protectedMemory;
		public VkBool32 samplerYcbcrConversion;
		public VkBool32 shaderDrawParameters;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVulkan11Properties
	{
		public VkStructureType sType;
		public void* pNext;
		public fixed byte deviceUUID[(int)VulkanNative.VK_UUID_SIZE];
		public fixed byte driverUUID[(int)VulkanNative.VK_UUID_SIZE];
		public fixed byte deviceLUID[(int)VulkanNative.VK_LUID_SIZE];
		public uint deviceNodeMask;
		public VkBool32 deviceLUIDValid;
		public uint subgroupSize;
		public VkShaderStageFlags subgroupSupportedStages;
		public VkSubgroupFeatureFlags subgroupSupportedOperations;
		public VkBool32 subgroupQuadOperationsInAllStages;
		public VkPointClippingBehavior pointClippingBehavior;
		public uint maxMultiviewViewCount;
		public uint maxMultiviewInstanceIndex;
		public VkBool32 protectedNoFault;
		public uint maxPerSetDescriptors;
		public ulong maxMemoryAllocationSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVulkan12Features
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 samplerMirrorClampToEdge;
		public VkBool32 drawIndirectCount;
		public VkBool32 storageBuffer8BitAccess;
		public VkBool32 uniformAndStorageBuffer8BitAccess;
		public VkBool32 storagePushConstant8;
		public VkBool32 shaderBufferInt64Atomics;
		public VkBool32 shaderSharedInt64Atomics;
		public VkBool32 shaderFloat16;
		public VkBool32 shaderInt8;
		public VkBool32 descriptorIndexing;
		public VkBool32 shaderInputAttachmentArrayDynamicIndexing;
		public VkBool32 shaderUniformTexelBufferArrayDynamicIndexing;
		public VkBool32 shaderStorageTexelBufferArrayDynamicIndexing;
		public VkBool32 shaderUniformBufferArrayNonUniformIndexing;
		public VkBool32 shaderSampledImageArrayNonUniformIndexing;
		public VkBool32 shaderStorageBufferArrayNonUniformIndexing;
		public VkBool32 shaderStorageImageArrayNonUniformIndexing;
		public VkBool32 shaderInputAttachmentArrayNonUniformIndexing;
		public VkBool32 shaderUniformTexelBufferArrayNonUniformIndexing;
		public VkBool32 shaderStorageTexelBufferArrayNonUniformIndexing;
		public VkBool32 descriptorBindingUniformBufferUpdateAfterBind;
		public VkBool32 descriptorBindingSampledImageUpdateAfterBind;
		public VkBool32 descriptorBindingStorageImageUpdateAfterBind;
		public VkBool32 descriptorBindingStorageBufferUpdateAfterBind;
		public VkBool32 descriptorBindingUniformTexelBufferUpdateAfterBind;
		public VkBool32 descriptorBindingStorageTexelBufferUpdateAfterBind;
		public VkBool32 descriptorBindingUpdateUnusedWhilePending;
		public VkBool32 descriptorBindingPartiallyBound;
		public VkBool32 descriptorBindingVariableDescriptorCount;
		public VkBool32 runtimeDescriptorArray;
		public VkBool32 samplerFilterMinmax;
		public VkBool32 scalarBlockLayout;
		public VkBool32 imagelessFramebuffer;
		public VkBool32 uniformBufferStandardLayout;
		public VkBool32 shaderSubgroupExtendedTypes;
		public VkBool32 separateDepthStencilLayouts;
		public VkBool32 hostQueryReset;
		public VkBool32 timelineSemaphore;
		public VkBool32 bufferDeviceAddress;
		public VkBool32 bufferDeviceAddressCaptureReplay;
		public VkBool32 bufferDeviceAddressMultiDevice;
		public VkBool32 vulkanMemoryModel;
		public VkBool32 vulkanMemoryModelDeviceScope;
		public VkBool32 vulkanMemoryModelAvailabilityVisibilityChains;
		public VkBool32 shaderOutputViewportIndex;
		public VkBool32 shaderOutputLayer;
		public VkBool32 subgroupBroadcastDynamicId;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVulkan12Properties
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDriverId driverID;
		public fixed byte driverName[(int)VulkanNative.VK_MAX_DRIVER_NAME_SIZE];
		public fixed byte driverInfo[(int)VulkanNative.VK_MAX_DRIVER_INFO_SIZE];
		public VkConformanceVersion conformanceVersion;
		public VkShaderFloatControlsIndependence denormBehaviorIndependence;
		public VkShaderFloatControlsIndependence roundingModeIndependence;
		public VkBool32 shaderSignedZeroInfNanPreserveFloat16;
		public VkBool32 shaderSignedZeroInfNanPreserveFloat32;
		public VkBool32 shaderSignedZeroInfNanPreserveFloat64;
		public VkBool32 shaderDenormPreserveFloat16;
		public VkBool32 shaderDenormPreserveFloat32;
		public VkBool32 shaderDenormPreserveFloat64;
		public VkBool32 shaderDenormFlushToZeroFloat16;
		public VkBool32 shaderDenormFlushToZeroFloat32;
		public VkBool32 shaderDenormFlushToZeroFloat64;
		public VkBool32 shaderRoundingModeRTEFloat16;
		public VkBool32 shaderRoundingModeRTEFloat32;
		public VkBool32 shaderRoundingModeRTEFloat64;
		public VkBool32 shaderRoundingModeRTZFloat16;
		public VkBool32 shaderRoundingModeRTZFloat32;
		public VkBool32 shaderRoundingModeRTZFloat64;
		public uint maxUpdateAfterBindDescriptorsInAllPools;
		public VkBool32 shaderUniformBufferArrayNonUniformIndexingNative;
		public VkBool32 shaderSampledImageArrayNonUniformIndexingNative;
		public VkBool32 shaderStorageBufferArrayNonUniformIndexingNative;
		public VkBool32 shaderStorageImageArrayNonUniformIndexingNative;
		public VkBool32 shaderInputAttachmentArrayNonUniformIndexingNative;
		public VkBool32 robustBufferAccessUpdateAfterBind;
		public VkBool32 quadDivergentImplicitLod;
		public uint maxPerStageDescriptorUpdateAfterBindSamplers;
		public uint maxPerStageDescriptorUpdateAfterBindUniformBuffers;
		public uint maxPerStageDescriptorUpdateAfterBindStorageBuffers;
		public uint maxPerStageDescriptorUpdateAfterBindSampledImages;
		public uint maxPerStageDescriptorUpdateAfterBindStorageImages;
		public uint maxPerStageDescriptorUpdateAfterBindInputAttachments;
		public uint maxPerStageUpdateAfterBindResources;
		public uint maxDescriptorSetUpdateAfterBindSamplers;
		public uint maxDescriptorSetUpdateAfterBindUniformBuffers;
		public uint maxDescriptorSetUpdateAfterBindUniformBuffersDynamic;
		public uint maxDescriptorSetUpdateAfterBindStorageBuffers;
		public uint maxDescriptorSetUpdateAfterBindStorageBuffersDynamic;
		public uint maxDescriptorSetUpdateAfterBindSampledImages;
		public uint maxDescriptorSetUpdateAfterBindStorageImages;
		public uint maxDescriptorSetUpdateAfterBindInputAttachments;
		public VkResolveModeFlags supportedDepthResolveModes;
		public VkResolveModeFlags supportedStencilResolveModes;
		public VkBool32 independentResolveNone;
		public VkBool32 independentResolve;
		public VkBool32 filterMinmaxSingleComponentFormats;
		public VkBool32 filterMinmaxImageComponentMapping;
		public ulong maxTimelineSemaphoreValueDifference;
		public VkSampleCountFlags framebufferIntegerColorSampleCounts;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVulkan13Features
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 robustImageAccess;
		public VkBool32 inlineUniformBlock;
		public VkBool32 descriptorBindingInlineUniformBlockUpdateAfterBind;
		public VkBool32 pipelineCreationCacheControl;
		public VkBool32 privateData;
		public VkBool32 shaderDemoteToHelperInvocation;
		public VkBool32 shaderTerminateInvocation;
		public VkBool32 subgroupSizeControl;
		public VkBool32 computeFullSubgroups;
		public VkBool32 synchronization2;
		public VkBool32 textureCompressionASTC_HDR;
		public VkBool32 shaderZeroInitializeWorkgroupMemory;
		public VkBool32 dynamicRendering;
		public VkBool32 shaderIntegerDotProduct;
		public VkBool32 maintenance4;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVulkan13Properties
	{
		public VkStructureType sType;
		public void* pNext;
		public uint minSubgroupSize;
		public uint maxSubgroupSize;
		public uint maxComputeWorkgroupSubgroups;
		public VkShaderStageFlags requiredSubgroupSizeStages;
		public uint maxInlineUniformBlockSize;
		public uint maxPerStageDescriptorInlineUniformBlocks;
		public uint maxPerStageDescriptorUpdateAfterBindInlineUniformBlocks;
		public uint maxDescriptorSetInlineUniformBlocks;
		public uint maxDescriptorSetUpdateAfterBindInlineUniformBlocks;
		public uint maxInlineUniformTotalSize;
		public VkBool32 integerDotProduct8BitUnsignedAccelerated;
		public VkBool32 integerDotProduct8BitSignedAccelerated;
		public VkBool32 integerDotProduct8BitMixedSignednessAccelerated;
		public VkBool32 integerDotProduct4x8BitPackedUnsignedAccelerated;
		public VkBool32 integerDotProduct4x8BitPackedSignedAccelerated;
		public VkBool32 integerDotProduct4x8BitPackedMixedSignednessAccelerated;
		public VkBool32 integerDotProduct16BitUnsignedAccelerated;
		public VkBool32 integerDotProduct16BitSignedAccelerated;
		public VkBool32 integerDotProduct16BitMixedSignednessAccelerated;
		public VkBool32 integerDotProduct32BitUnsignedAccelerated;
		public VkBool32 integerDotProduct32BitSignedAccelerated;
		public VkBool32 integerDotProduct32BitMixedSignednessAccelerated;
		public VkBool32 integerDotProduct64BitUnsignedAccelerated;
		public VkBool32 integerDotProduct64BitSignedAccelerated;
		public VkBool32 integerDotProduct64BitMixedSignednessAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating8BitUnsignedAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating8BitSignedAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating8BitMixedSignednessAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating4x8BitPackedUnsignedAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating4x8BitPackedSignedAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating4x8BitPackedMixedSignednessAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating16BitUnsignedAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating16BitSignedAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating16BitMixedSignednessAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating32BitUnsignedAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating32BitSignedAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating32BitMixedSignednessAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating64BitUnsignedAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating64BitSignedAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating64BitMixedSignednessAccelerated;
		public ulong storageTexelBufferOffsetAlignmentBytes;
		public VkBool32 storageTexelBufferOffsetSingleTexelAlignment;
		public ulong uniformTexelBufferOffsetAlignmentBytes;
		public VkBool32 uniformTexelBufferOffsetSingleTexelAlignment;
		public ulong maxBufferSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVulkan14Features
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 globalPriorityQuery;
		public VkBool32 shaderSubgroupRotate;
		public VkBool32 shaderSubgroupRotateClustered;
		public VkBool32 shaderFloatControls2;
		public VkBool32 shaderExpectAssume;
		public VkBool32 rectangularLines;
		public VkBool32 bresenhamLines;
		public VkBool32 smoothLines;
		public VkBool32 stippledRectangularLines;
		public VkBool32 stippledBresenhamLines;
		public VkBool32 stippledSmoothLines;
		public VkBool32 vertexAttributeInstanceRateDivisor;
		public VkBool32 vertexAttributeInstanceRateZeroDivisor;
		public VkBool32 indexTypeUint8;
		public VkBool32 dynamicRenderingLocalRead;
		public VkBool32 maintenance5;
		public VkBool32 maintenance6;
		public VkBool32 pipelineProtectedAccess;
		public VkBool32 pipelineRobustness;
		public VkBool32 hostImageCopy;
		public VkBool32 pushDescriptor;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVulkan14Properties
	{
		public VkStructureType sType;
		public void* pNext;
		public uint lineSubPixelPrecisionBits;
		public uint maxVertexAttribDivisor;
		public VkBool32 supportsNonZeroFirstInstance;
		public uint maxPushDescriptors;
		public VkBool32 dynamicRenderingLocalReadDepthStencilAttachments;
		public VkBool32 dynamicRenderingLocalReadMultisampledAttachments;
		public VkBool32 earlyFragmentMultisampleCoverageAfterSampleCounting;
		public VkBool32 earlyFragmentSampleMaskTestBeforeSampleCounting;
		public VkBool32 depthStencilSwizzleOneSupport;
		public VkBool32 polygonModePointSize;
		public VkBool32 nonStrictSinglePixelWideLinesUseParallelogram;
		public VkBool32 nonStrictWideLinesUseParallelogram;
		public VkBool32 blockTexelViewCompatibleMultipleLayers;
		public uint maxCombinedImageSamplerDescriptorCount;
		public VkBool32 fragmentShadingRateClampCombinerInputs;
		public VkPipelineRobustnessBufferBehavior defaultRobustnessStorageBuffers;
		public VkPipelineRobustnessBufferBehavior defaultRobustnessUniformBuffers;
		public VkPipelineRobustnessBufferBehavior defaultRobustnessVertexInputs;
		public VkPipelineRobustnessImageBehavior defaultRobustnessImages;
		public uint copySrcLayoutCount;
		public VkImageLayout* pCopySrcLayouts;
		public uint copyDstLayoutCount;
		public VkImageLayout* pCopyDstLayouts;
		public fixed byte optimalTilingLayoutUUID[(int)VulkanNative.VK_UUID_SIZE];
		public VkBool32 identicalMemoryTypeRequirements;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineCompilerControlCreateInfoAMD
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipelineCompilerControlFlagsAMD compilerControlFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCoherentMemoryFeaturesAMD
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 deviceCoherentMemory;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkGpaPerfBlockPropertiesAMD
	{
		public VkGpaPerfBlockAMD blockType;
		public uint flags;
		public uint instanceCount;
		public uint maxEventID;
		public uint maxGlobalOnlyCounters;
		public uint maxGlobalSharedCounters;
		public uint maxStreamingCounters;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceGpaFeaturesAMD
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 perfCounters;
		public VkBool32 streamingPerfCounters;
		public VkBool32 sqThreadTracing;
		public VkBool32 clockModes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceGpaPropertiesAMD
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public ulong maxSqttSeBufferSize;
		public uint shaderEngineCount;
		public uint perfBlockCount;
		public VkGpaPerfBlockPropertiesAMD* pPerfBlocks;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceGpaProperties2AMD
	{
		public VkStructureType sType;
		public void* pNext;
		public uint revisionId;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkGpaPerfCounterAMD
	{
		public VkGpaPerfBlockAMD blockType;
		public uint blockInstance;
		public uint eventID;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkGpaSampleBeginInfoAMD
	{
		public VkStructureType sType;
		public void* pNext;
		public VkGpaSampleTypeAMD sampleType;
		public VkBool32 sampleInternalOperations;
		public VkBool32 cacheFlushOnCounterCollection;
		public VkBool32 sqShaderMaskEnable;
		public VkGpaSqShaderStageFlagsAMD sqShaderMask;
		public uint perfCounterCount;
		public VkGpaPerfCounterAMD* pPerfCounters;
		public uint streamingPerfTraceSampleInterval;
		public ulong perfCounterDeviceMemoryLimit;
		public VkBool32 sqThreadTraceEnable;
		public VkBool32 sqThreadTraceSuppressInstructionTokens;
		public ulong sqThreadTraceDeviceMemoryLimit;
		public VkPipelineStageFlags timingPreSample;
		public VkPipelineStageFlags timingPostSample;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkGpaDeviceClockModeInfoAMD
	{
		public VkStructureType sType;
		public void* pNext;
		public VkGpaDeviceClockModeAMD clockMode;
		public float memoryClockRatioToPeak;
		public float engineClockRatioToPeak;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkGpaDeviceGetClockInfoAMD
	{
		public VkStructureType sType;
		public void* pNext;
		public float memoryClockRatioToPeak;
		public float engineClockRatioToPeak;
		public uint memoryClockFrequency;
		public uint engineClockFrequency;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkGpaSessionCreateInfoAMD
	{
		public VkStructureType sType;
		public void* pNext;
		public VkGpaSessionAMD secondaryCopySource;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkFaultData
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFaultLevel faultLevel;
		public VkFaultType faultType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkFaultCallbackInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint faultCount;
		public VkFaultData* pFaults;
		public IntPtr pfnFaultCallback;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceToolProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public fixed byte name[(int)VulkanNative.VK_MAX_EXTENSION_NAME_SIZE];
		public fixed byte version[(int)VulkanNative.VK_MAX_EXTENSION_NAME_SIZE];
		public VkToolPurposeFlags purposes;
		public fixed byte description[(int)VulkanNative.VK_MAX_DESCRIPTION_SIZE];
		public fixed byte layer[(int)VulkanNative.VK_MAX_EXTENSION_NAME_SIZE];
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSamplerCustomBorderColorCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkClearColorValue customBorderColor;
		public VkFormat format;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCustomBorderColorPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxCustomBorderColorSamplers;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCustomBorderColorFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 customBorderColors;
		public VkBool32 customBorderColorWithoutFormat;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSamplerBorderColorComponentMappingCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkComponentMapping components;
		public VkBool32 srgb;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceBorderColorSwizzleFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 borderColorSwizzle;
		public VkBool32 borderColorSwizzleFromImage;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAccelerationStructureGeometryTrianglesDataKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFormat vertexFormat;
		public VkDeviceOrHostAddressConstKHR vertexData;
		public ulong vertexStride;
		public uint maxVertex;
		public VkIndexType indexType;
		public VkDeviceOrHostAddressConstKHR indexData;
		public VkDeviceOrHostAddressConstKHR transformData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAccelerationStructureGeometryAabbsDataKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceOrHostAddressConstKHR data;
		public ulong stride;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAccelerationStructureGeometryInstancesDataKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 arrayOfPointers;
		public VkDeviceOrHostAddressConstKHR data;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAccelerationStructureGeometryLinearSweptSpheresDataNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFormat vertexFormat;
		public VkDeviceOrHostAddressConstKHR vertexData;
		public ulong vertexStride;
		public VkFormat radiusFormat;
		public VkDeviceOrHostAddressConstKHR radiusData;
		public ulong radiusStride;
		public VkIndexType indexType;
		public VkDeviceOrHostAddressConstKHR indexData;
		public ulong indexStride;
		public VkRayTracingLssIndexingModeNV indexingMode;
		public VkRayTracingLssPrimitiveEndCapsModeNV endCapsMode;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAccelerationStructureGeometrySpheresDataNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFormat vertexFormat;
		public VkDeviceOrHostAddressConstKHR vertexData;
		public ulong vertexStride;
		public VkFormat radiusFormat;
		public VkDeviceOrHostAddressConstKHR radiusData;
		public ulong radiusStride;
		public VkIndexType indexType;
		public VkDeviceOrHostAddressConstKHR indexData;
		public ulong indexStride;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAccelerationStructureGeometryKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkGeometryTypeKHR geometryType;
		public VkAccelerationStructureGeometryDataKHR geometry;
		public VkGeometryFlagsKHR flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAccelerationStructureBuildGeometryInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkAccelerationStructureTypeKHR type;
		public VkBuildAccelerationStructureFlagsKHR flags;
		public VkBuildAccelerationStructureModeKHR mode;
		public VkAccelerationStructureKHR srcAccelerationStructure;
		public VkAccelerationStructureKHR dstAccelerationStructure;
		public uint geometryCount;
		public VkAccelerationStructureGeometryKHR* pGeometries;
		public VkAccelerationStructureGeometryKHR** ppGeometries;
		public VkDeviceOrHostAddressKHR scratchData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAccelerationStructureBuildRangeInfoKHR
	{
		public uint primitiveCount;
		public uint primitiveOffset;
		public uint firstVertex;
		public uint transformOffset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAccelerationStructureCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkAccelerationStructureCreateFlagsKHR createFlags;
		public VkBuffer buffer;
		public ulong offset;
		public ulong size;
		public VkAccelerationStructureTypeKHR type;
		public ulong deviceAddress;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAabbPositionsKHR
	{
		public float minX;
		public float minY;
		public float minZ;
		public float maxX;
		public float maxY;
		public float maxZ;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkTransformMatrixKHR
	{
		public float matrix_0;
		public float matrix_1;
		public float matrix_2;
		public float matrix_3;
		public float matrix_4;
		public float matrix_5;
		public float matrix_6;
		public float matrix_7;
		public float matrix_8;
		public float matrix_9;
		public float matrix_10;
		public float matrix_11;
	}

	[StructLayout(LayoutKind.Explicit)]
	public unsafe partial struct VkAccelerationStructureInstanceKHR
	{
		[FieldOffset(0)]
		public VkTransformMatrixKHR transform;
		[FieldOffset(48)]
		public uint instanceCustomIndex;
		[FieldOffset(51)]
		public uint mask;
		[FieldOffset(52)]
		public uint instanceShaderBindingTableRecordOffset;
		[FieldOffset(55)]
		public VkGeometryInstanceFlagsKHR flags;
		[FieldOffset(56)]
		public ulong accelerationStructureReference;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAccelerationStructureDeviceAddressInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkAccelerationStructureKHR accelerationStructure;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAccelerationStructureVersionInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public byte* pVersionData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCopyAccelerationStructureInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkAccelerationStructureKHR src;
		public VkAccelerationStructureKHR dst;
		public VkCopyAccelerationStructureModeKHR mode;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCopyAccelerationStructureToMemoryInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkAccelerationStructureKHR src;
		public VkDeviceOrHostAddressKHR dst;
		public VkCopyAccelerationStructureModeKHR mode;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCopyMemoryToAccelerationStructureInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceOrHostAddressConstKHR src;
		public VkAccelerationStructureKHR dst;
		public VkCopyAccelerationStructureModeKHR mode;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRayTracingPipelineInterfaceCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxPipelineRayPayloadSize;
		public uint maxPipelineRayHitAttributeSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineLibraryCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint libraryCount;
		public VkPipeline* pLibraries;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRefreshObjectKHR
	{
		public VkObjectType objectType;
		public ulong objectHandle;
		public VkRefreshObjectFlagsKHR flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRefreshObjectListKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint objectCount;
		public VkRefreshObjectKHR* pObjects;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceExtendedDynamicStateFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 extendedDynamicState;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceExtendedDynamicState2FeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 extendedDynamicState2;
		public VkBool32 extendedDynamicState2LogicOp;
		public VkBool32 extendedDynamicState2PatchControlPoints;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceExtendedDynamicState3FeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 extendedDynamicState3TessellationDomainOrigin;
		public VkBool32 extendedDynamicState3DepthClampEnable;
		public VkBool32 extendedDynamicState3PolygonMode;
		public VkBool32 extendedDynamicState3RasterizationSamples;
		public VkBool32 extendedDynamicState3SampleMask;
		public VkBool32 extendedDynamicState3AlphaToCoverageEnable;
		public VkBool32 extendedDynamicState3AlphaToOneEnable;
		public VkBool32 extendedDynamicState3LogicOpEnable;
		public VkBool32 extendedDynamicState3ColorBlendEnable;
		public VkBool32 extendedDynamicState3ColorBlendEquation;
		public VkBool32 extendedDynamicState3ColorWriteMask;
		public VkBool32 extendedDynamicState3RasterizationStream;
		public VkBool32 extendedDynamicState3ConservativeRasterizationMode;
		public VkBool32 extendedDynamicState3ExtraPrimitiveOverestimationSize;
		public VkBool32 extendedDynamicState3DepthClipEnable;
		public VkBool32 extendedDynamicState3SampleLocationsEnable;
		public VkBool32 extendedDynamicState3ColorBlendAdvanced;
		public VkBool32 extendedDynamicState3ProvokingVertexMode;
		public VkBool32 extendedDynamicState3LineRasterizationMode;
		public VkBool32 extendedDynamicState3LineStippleEnable;
		public VkBool32 extendedDynamicState3DepthClipNegativeOneToOne;
		public VkBool32 extendedDynamicState3ViewportWScalingEnable;
		public VkBool32 extendedDynamicState3ViewportSwizzle;
		public VkBool32 extendedDynamicState3CoverageToColorEnable;
		public VkBool32 extendedDynamicState3CoverageToColorLocation;
		public VkBool32 extendedDynamicState3CoverageModulationMode;
		public VkBool32 extendedDynamicState3CoverageModulationTableEnable;
		public VkBool32 extendedDynamicState3CoverageModulationTable;
		public VkBool32 extendedDynamicState3CoverageReductionMode;
		public VkBool32 extendedDynamicState3RepresentativeFragmentTestEnable;
		public VkBool32 extendedDynamicState3ShadingRateImageEnable;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceExtendedDynamicState3PropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 dynamicPrimitiveTopologyUnrestricted;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceExtendedFlagsFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 extendedFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkColorBlendEquationEXT
	{
		public VkBlendFactor srcColorBlendFactor;
		public VkBlendFactor dstColorBlendFactor;
		public VkBlendOp colorBlendOp;
		public VkBlendFactor srcAlphaBlendFactor;
		public VkBlendFactor dstAlphaBlendFactor;
		public VkBlendOp alphaBlendOp;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkColorBlendAdvancedEXT
	{
		public VkBlendOp advancedBlendOp;
		public VkBool32 srcPremultiplied;
		public VkBool32 dstPremultiplied;
		public VkBlendOverlapEXT blendOverlap;
		public VkBool32 clampResults;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderPassTransformBeginInfoQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSurfaceTransformFlagsKHR transform;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCopyCommandTransformInfoQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSurfaceTransformFlagsKHR transform;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCommandBufferInheritanceRenderPassTransformInfoQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSurfaceTransformFlagsKHR transform;
		public VkRect2D renderArea;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePartitionedAccelerationStructureFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 partitionedAccelerationStructure;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePartitionedAccelerationStructurePropertiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxPartitionCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBuildPartitionedAccelerationStructureIndirectCommandNV
	{
		public VkPartitionedAccelerationStructureOpTypeNV opType;
		public uint argCount;
		public VkStridedDeviceAddressNV argData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPartitionedAccelerationStructureFlagsNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 enablePartitionTranslation;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPartitionedAccelerationStructureWriteInstanceDataNV
	{
		public VkTransformMatrixKHR transform;
		public float explicitAABB_0;
		public float explicitAABB_1;
		public float explicitAABB_2;
		public float explicitAABB_3;
		public float explicitAABB_4;
		public float explicitAABB_5;
		public uint instanceID;
		public uint instanceMask;
		public uint instanceContributionToHitGroupIndex;
		public VkPartitionedAccelerationStructureInstanceFlagsNV instanceFlags;
		public uint instanceIndex;
		public uint partitionIndex;
		public ulong accelerationStructure;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPartitionedAccelerationStructureUpdateInstanceDataNV
	{
		public uint instanceIndex;
		public uint instanceContributionToHitGroupIndex;
		public ulong accelerationStructure;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPartitionedAccelerationStructureWritePartitionTranslationDataNV
	{
		public uint partitionIndex;
		public float partitionTranslation_0;
		public float partitionTranslation_1;
		public float partitionTranslation_2;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkWriteDescriptorSetPartitionedAccelerationStructureNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint accelerationStructureCount;
		public ulong* pAccelerationStructures;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPartitionedAccelerationStructureInstancesInputNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBuildAccelerationStructureFlagsKHR flags;
		public uint instanceCount;
		public uint maxInstancePerPartitionCount;
		public uint partitionCount;
		public uint maxInstanceInGlobalPartitionCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBuildPartitionedAccelerationStructureInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPartitionedAccelerationStructureInstancesInputNV input;
		public ulong srcAccelerationStructureData;
		public ulong dstAccelerationStructureData;
		public ulong scratchData;
		public ulong srcInfos;
		public ulong srcInfosCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDiagnosticsConfigFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 diagnosticsConfig;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceDiagnosticsConfigCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceDiagnosticsConfigFlagsNV flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineOfflineCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public fixed byte pipelineIdentifier[(int)VulkanNative.VK_UUID_SIZE];
		public VkPipelineMatchControl matchControl;
		public ulong poolEntrySize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceZeroInitializeWorkgroupMemoryFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderZeroInitializeWorkgroupMemory;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderSubgroupUniformControlFlowFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderSubgroupUniformControlFlow;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceRobustness2FeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 robustBufferAccess2;
		public VkBool32 robustImageAccess2;
		public VkBool32 nullDescriptor;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceRobustness2PropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong robustStorageBufferAccessSizeAlignment;
		public ulong robustUniformBufferAccessSizeAlignment;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceImageRobustnessFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 robustImageAccess;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceWorkgroupMemoryExplicitLayoutFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 workgroupMemoryExplicitLayout;
		public VkBool32 workgroupMemoryExplicitLayoutScalarBlockLayout;
		public VkBool32 workgroupMemoryExplicitLayout8BitAccess;
		public VkBool32 workgroupMemoryExplicitLayout16BitAccess;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevice4444FormatsFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 formatA4R4G4B4;
		public VkBool32 formatA4B4G4R4;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceSubpassShadingFeaturesHUAWEI
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 subpassShading;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceClusterCullingShaderFeaturesHUAWEI
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 clustercullingShader;
		public VkBool32 multiviewClusterCullingShader;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceClusterCullingShaderVrsFeaturesHUAWEI
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 clusterShadingRate;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBufferCopy2
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong srcOffset;
		public ulong dstOffset;
		public ulong size;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageCopy2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageSubresourceLayers srcSubresource;
		public VkOffset3D srcOffset;
		public VkImageSubresourceLayers dstSubresource;
		public VkOffset3D dstOffset;
		public VkExtent3D extent;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageBlit2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageSubresourceLayers srcSubresource;
		public VkOffset3D srcOffsets_0;
		public VkOffset3D srcOffsets_1;
		public VkImageSubresourceLayers dstSubresource;
		public VkOffset3D dstOffsets_0;
		public VkOffset3D dstOffsets_1;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBufferImageCopy2
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong bufferOffset;
		public uint bufferRowLength;
		public uint bufferImageHeight;
		public VkImageSubresourceLayers imageSubresource;
		public VkOffset3D imageOffset;
		public VkExtent3D imageExtent;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageResolve2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageSubresourceLayers srcSubresource;
		public VkOffset3D srcOffset;
		public VkImageSubresourceLayers dstSubresource;
		public VkOffset3D dstOffset;
		public VkExtent3D extent;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCopyBufferInfo2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBuffer srcBuffer;
		public VkBuffer dstBuffer;
		public uint regionCount;
		public VkBufferCopy2* pRegions;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCopyImageInfo2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImage srcImage;
		public VkImageLayout srcImageLayout;
		public VkImage dstImage;
		public VkImageLayout dstImageLayout;
		public uint regionCount;
		public VkImageCopy2* pRegions;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBlitImageInfo2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImage srcImage;
		public VkImageLayout srcImageLayout;
		public VkImage dstImage;
		public VkImageLayout dstImageLayout;
		public uint regionCount;
		public VkImageBlit2* pRegions;
		public VkFilter filter;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCopyBufferToImageInfo2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBuffer srcBuffer;
		public VkImage dstImage;
		public VkImageLayout dstImageLayout;
		public uint regionCount;
		public VkBufferImageCopy2* pRegions;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCopyImageToBufferInfo2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImage srcImage;
		public VkImageLayout srcImageLayout;
		public VkBuffer dstBuffer;
		public uint regionCount;
		public VkBufferImageCopy2* pRegions;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkResolveImageInfo2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImage srcImage;
		public VkImageLayout srcImageLayout;
		public VkImage dstImage;
		public VkImageLayout dstImageLayout;
		public uint regionCount;
		public VkImageResolve2* pRegions;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderImageAtomicInt64FeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderImageInt64Atomics;
		public VkBool32 sparseImageInt64Atomics;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkFragmentShadingRateAttachmentInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkAttachmentReference2* pFragmentShadingRateAttachment;
		public VkExtent2D shadingRateAttachmentTexelSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineFragmentShadingRateStateCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExtent2D fragmentSize;
		public VkFragmentShadingRateCombinerOpKHR combinerOps_0;
		public VkFragmentShadingRateCombinerOpKHR combinerOps_1;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceFragmentShadingRateFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 pipelineFragmentShadingRate;
		public VkBool32 primitiveFragmentShadingRate;
		public VkBool32 attachmentFragmentShadingRate;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceFragmentShadingRatePropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExtent2D minFragmentShadingRateAttachmentTexelSize;
		public VkExtent2D maxFragmentShadingRateAttachmentTexelSize;
		public uint maxFragmentShadingRateAttachmentTexelSizeAspectRatio;
		public VkBool32 primitiveFragmentShadingRateWithMultipleViewports;
		public VkBool32 layeredShadingRateAttachments;
		public VkBool32 fragmentShadingRateNonTrivialCombinerOps;
		public VkExtent2D maxFragmentSize;
		public uint maxFragmentSizeAspectRatio;
		public uint maxFragmentShadingRateCoverageSamples;
		public VkSampleCountFlags maxFragmentShadingRateRasterizationSamples;
		public VkBool32 fragmentShadingRateWithShaderDepthStencilWrites;
		public VkBool32 fragmentShadingRateWithSampleMask;
		public VkBool32 fragmentShadingRateWithShaderSampleMask;
		public VkBool32 fragmentShadingRateWithConservativeRasterization;
		public VkBool32 fragmentShadingRateWithFragmentShaderInterlock;
		public VkBool32 fragmentShadingRateWithCustomSampleLocations;
		public VkBool32 fragmentShadingRateStrictMultiplyCombiner;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceFragmentShadingRateKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSampleCountFlags sampleCounts;
		public VkExtent2D fragmentSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderTerminateInvocationFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderTerminateInvocation;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceFragmentShadingRateEnumsFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 fragmentShadingRateEnums;
		public VkBool32 supersampleFragmentShadingRates;
		public VkBool32 noInvocationFragmentShadingRates;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceFragmentShadingRateEnumsPropertiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSampleCountFlags maxFragmentShadingRateInvocationCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineFragmentShadingRateEnumStateCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFragmentShadingRateTypeNV shadingRateType;
		public VkFragmentShadingRateNV shadingRate;
		public VkFragmentShadingRateCombinerOpKHR combinerOps_0;
		public VkFragmentShadingRateCombinerOpKHR combinerOps_1;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAccelerationStructureBuildSizesInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong accelerationStructureSize;
		public ulong updateScratchSize;
		public ulong buildScratchSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceImage2DViewOf3DFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 image2DViewOf3D;
		public VkBool32 sampler2DViewOf3D;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceImageSlicedViewOf3DFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 imageSlicedViewOf3D;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceAttachmentFeedbackLoopDynamicStateFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 attachmentFeedbackLoopDynamicState;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceLegacyVertexAttributesFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 legacyVertexAttributes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceLegacyVertexAttributesPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 nativeUnalignedPerformance;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMutableDescriptorTypeFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 mutableDescriptorType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMutableDescriptorTypeListEXT
	{
		public uint descriptorTypeCount;
		public VkDescriptorType* pDescriptorTypes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMutableDescriptorTypeCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint mutableDescriptorTypeListCount;
		public VkMutableDescriptorTypeListEXT* pMutableDescriptorTypeLists;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDepthClipControlFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 depthClipControl;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceZeroInitializeDeviceMemoryFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 zeroInitializeDeviceMemory;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBeginCustomResolveInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCustomResolveFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 customResolve;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCustomResolveCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 customResolve;
		public uint colorAttachmentCount;
		public VkFormat* pColorAttachmentFormats;
		public VkFormat depthAttachmentFormat;
		public VkFormat stencilAttachmentFormat;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDeviceGeneratedCommandsFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 deviceGeneratedCommands;
		public VkBool32 dynamicGeneratedPipelineLayout;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDeviceGeneratedCommandsPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxIndirectPipelineCount;
		public uint maxIndirectShaderObjectCount;
		public uint maxIndirectSequenceCount;
		public uint maxIndirectCommandsTokenCount;
		public uint maxIndirectCommandsTokenOffset;
		public uint maxIndirectCommandsIndirectStride;
		public VkIndirectCommandsInputModeFlagsEXT supportedIndirectCommandsInputModes;
		public VkShaderStageFlags supportedIndirectCommandsShaderStages;
		public VkShaderStageFlags supportedIndirectCommandsShaderStagesPipelineBinding;
		public VkShaderStageFlags supportedIndirectCommandsShaderStagesShaderBinding;
		public VkBool32 deviceGeneratedCommandsTransformFeedback;
		public VkBool32 deviceGeneratedCommandsMultiDrawIndirectCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkGeneratedCommandsPipelineInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipeline pipeline;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkGeneratedCommandsShaderInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint shaderCount;
		public VkShaderEXT* pShaders;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkGeneratedCommandsMemoryRequirementsInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkIndirectExecutionSetEXT indirectExecutionSet;
		public VkIndirectCommandsLayoutEXT indirectCommandsLayout;
		public uint maxSequenceCount;
		public uint maxDrawCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkIndirectExecutionSetPipelineInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipeline initialPipeline;
		public uint maxPipelineCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkIndirectExecutionSetShaderLayoutInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint setLayoutCount;
		public VkDescriptorSetLayout* pSetLayouts;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkIndirectExecutionSetShaderInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint shaderCount;
		public VkShaderEXT* pInitialShaders;
		public VkIndirectExecutionSetShaderLayoutInfoEXT* pSetLayoutInfos;
		public uint maxShaderCount;
		public uint pushConstantRangeCount;
		public VkPushConstantRange* pPushConstantRanges;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkIndirectExecutionSetCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkIndirectExecutionSetInfoTypeEXT type;
		public VkIndirectExecutionSetInfoEXT info;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkGeneratedCommandsInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkShaderStageFlags shaderStages;
		public VkIndirectExecutionSetEXT indirectExecutionSet;
		public VkIndirectCommandsLayoutEXT indirectCommandsLayout;
		public ulong indirectAddress;
		public ulong indirectAddressSize;
		public ulong preprocessAddress;
		public ulong preprocessSize;
		public uint maxSequenceCount;
		public ulong sequenceCountAddress;
		public uint maxDrawCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkWriteIndirectExecutionSetPipelineEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint index;
		public VkPipeline pipeline;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkWriteIndirectExecutionSetShaderEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint index;
		public VkShaderEXT shader;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkIndirectCommandsLayoutCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkIndirectCommandsLayoutUsageFlagsEXT flags;
		public VkShaderStageFlags shaderStages;
		public uint indirectStride;
		public VkPipelineLayout pipelineLayout;
		public uint tokenCount;
		public VkIndirectCommandsLayoutTokenEXT* pTokens;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkIndirectCommandsLayoutTokenEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkIndirectCommandsTokenTypeEXT type;
		public VkIndirectCommandsTokenDataEXT data;
		public uint offset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDrawIndirectCountIndirectCommandEXT
	{
		public ulong bufferAddress;
		public uint stride;
		public uint commandCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkIndirectCommandsVertexBufferTokenEXT
	{
		public uint vertexBindingUnit;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBindVertexBufferIndirectCommandEXT
	{
		public ulong bufferAddress;
		public uint size;
		public uint stride;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkIndirectCommandsIndexBufferTokenEXT
	{
		public VkIndirectCommandsInputModeFlagsEXT mode;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBindIndexBufferIndirectCommandEXT
	{
		public ulong bufferAddress;
		public uint size;
		public VkIndexType indexType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkIndirectCommandsPushConstantTokenEXT
	{
		public VkPushConstantRange updateRange;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkIndirectCommandsExecutionSetTokenEXT
	{
		public VkIndirectExecutionSetInfoTypeEXT type;
		public VkShaderStageFlags shaderStages;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineViewportDepthClipControlCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 negativeOneToOne;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDepthClampControlFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 depthClampControl;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineViewportDepthClampControlCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDepthClampModeEXT depthClampMode;
		public VkDepthClampRangeEXT* pDepthClampRange;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVertexInputDynamicStateFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 vertexInputDynamicState;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceExternalMemoryRDMAFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 externalMemoryRDMA;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderRelaxedExtendedInstructionFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderRelaxedExtendedInstruction;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVertexInputBindingDescription2EXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint binding;
		public uint stride;
		public VkVertexInputRate inputRate;
		public uint divisor;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVertexInputAttributeDescription2EXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint location;
		public uint binding;
		public VkFormat format;
		public uint offset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceColorWriteEnableFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 colorWriteEnable;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineColorWriteCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint attachmentCount;
		public VkBool32* pColorWriteEnables;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryBarrier2
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong srcStageMask;
		public ulong srcAccessMask;
		public ulong dstStageMask;
		public ulong dstAccessMask;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageMemoryBarrier2
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong srcStageMask;
		public ulong srcAccessMask;
		public ulong dstStageMask;
		public ulong dstAccessMask;
		public VkImageLayout oldLayout;
		public VkImageLayout newLayout;
		public uint srcQueueFamilyIndex;
		public uint dstQueueFamilyIndex;
		public VkImage image;
		public VkImageSubresourceRange subresourceRange;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBufferMemoryBarrier2
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong srcStageMask;
		public ulong srcAccessMask;
		public ulong dstStageMask;
		public ulong dstAccessMask;
		public uint srcQueueFamilyIndex;
		public uint dstQueueFamilyIndex;
		public VkBuffer buffer;
		public ulong offset;
		public ulong size;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryBarrierAccessFlags3KHR
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong srcAccessMask3;
		public ulong dstAccessMask3;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDependencyInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDependencyFlags dependencyFlags;
		public uint memoryBarrierCount;
		public VkMemoryBarrier2* pMemoryBarriers;
		public uint bufferMemoryBarrierCount;
		public VkBufferMemoryBarrier2* pBufferMemoryBarriers;
		public uint imageMemoryBarrierCount;
		public VkImageMemoryBarrier2* pImageMemoryBarriers;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSemaphoreSubmitInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSemaphore semaphore;
		public ulong value;
		public ulong stageMask;
		public uint deviceIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCommandBufferSubmitInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkCommandBuffer commandBuffer;
		public uint deviceMask;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSubmitInfo2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSubmitFlags flags;
		public uint waitSemaphoreInfoCount;
		public VkSemaphoreSubmitInfo* pWaitSemaphoreInfos;
		public uint commandBufferInfoCount;
		public VkCommandBufferSubmitInfo* pCommandBufferInfos;
		public uint signalSemaphoreInfoCount;
		public VkSemaphoreSubmitInfo* pSignalSemaphoreInfos;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkQueueFamilyCheckpointProperties2NV
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong checkpointExecutionStageMask;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCheckpointData2NV
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong stage;
		public void* pCheckpointMarker;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceSynchronization2Features
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 synchronization2;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceUnifiedImageLayoutsFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 unifiedImageLayouts;
		public VkBool32 unifiedImageLayoutsVideo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceHostImageCopyFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 hostImageCopy;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceHostImageCopyProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public uint copySrcLayoutCount;
		public VkImageLayout* pCopySrcLayouts;
		public uint copyDstLayoutCount;
		public VkImageLayout* pCopyDstLayouts;
		public fixed byte optimalTilingLayoutUUID[(int)VulkanNative.VK_UUID_SIZE];
		public VkBool32 identicalMemoryTypeRequirements;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryToImageCopy
	{
		public VkStructureType sType;
		public void* pNext;
		public void* pHostPointer;
		public uint memoryRowLength;
		public uint memoryImageHeight;
		public VkImageSubresourceLayers imageSubresource;
		public VkOffset3D imageOffset;
		public VkExtent3D imageExtent;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageToMemoryCopy
	{
		public VkStructureType sType;
		public void* pNext;
		public void* pHostPointer;
		public uint memoryRowLength;
		public uint memoryImageHeight;
		public VkImageSubresourceLayers imageSubresource;
		public VkOffset3D imageOffset;
		public VkExtent3D imageExtent;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCopyMemoryToImageInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkHostImageCopyFlags flags;
		public VkImage dstImage;
		public VkImageLayout dstImageLayout;
		public uint regionCount;
		public VkMemoryToImageCopy* pRegions;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCopyImageToMemoryInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkHostImageCopyFlags flags;
		public VkImage srcImage;
		public VkImageLayout srcImageLayout;
		public uint regionCount;
		public VkImageToMemoryCopy* pRegions;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCopyImageToImageInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkHostImageCopyFlags flags;
		public VkImage srcImage;
		public VkImageLayout srcImageLayout;
		public VkImage dstImage;
		public VkImageLayout dstImageLayout;
		public uint regionCount;
		public VkImageCopy2* pRegions;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkHostImageLayoutTransitionInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImage image;
		public VkImageLayout oldLayout;
		public VkImageLayout newLayout;
		public VkImageSubresourceRange subresourceRange;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSubresourceHostMemcpySize
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong size;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkHostImageCopyDevicePerformanceQuery
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 optimalDeviceAccess;
		public VkBool32 identicalMemoryLayout;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVulkanSC10Properties
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 deviceNoDynamicHostAllocations;
		public VkBool32 deviceDestroyFreesMemory;
		public VkBool32 commandPoolMultipleCommandBuffersRecording;
		public VkBool32 commandPoolResetCommandBuffer;
		public VkBool32 commandBufferSimultaneousUse;
		public VkBool32 secondaryCommandBufferNullOrImagelessFramebuffer;
		public VkBool32 recycleDescriptorSetMemory;
		public VkBool32 recyclePipelineMemory;
		public uint maxRenderPassSubpasses;
		public uint maxRenderPassDependencies;
		public uint maxSubpassInputAttachments;
		public uint maxSubpassPreserveAttachments;
		public uint maxFramebufferAttachments;
		public uint maxDescriptorSetLayoutBindings;
		public uint maxQueryFaultCount;
		public uint maxCallbackFaultCount;
		public uint maxCommandPoolCommandBuffers;
		public ulong maxCommandBufferSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelinePoolSize
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong poolEntrySize;
		public uint poolEntryCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceObjectReservationCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint pipelineCacheCreateInfoCount;
		public VkPipelineCacheCreateInfo* pPipelineCacheCreateInfos;
		public uint pipelinePoolSizeCount;
		public VkPipelinePoolSize* pPipelinePoolSizes;
		public uint semaphoreRequestCount;
		public uint commandBufferRequestCount;
		public uint fenceRequestCount;
		public uint deviceMemoryRequestCount;
		public uint bufferRequestCount;
		public uint imageRequestCount;
		public uint eventRequestCount;
		public uint queryPoolRequestCount;
		public uint bufferViewRequestCount;
		public uint imageViewRequestCount;
		public uint layeredImageViewRequestCount;
		public uint pipelineCacheRequestCount;
		public uint pipelineLayoutRequestCount;
		public uint renderPassRequestCount;
		public uint graphicsPipelineRequestCount;
		public uint computePipelineRequestCount;
		public uint descriptorSetLayoutRequestCount;
		public uint samplerRequestCount;
		public uint descriptorPoolRequestCount;
		public uint descriptorSetRequestCount;
		public uint framebufferRequestCount;
		public uint commandPoolRequestCount;
		public uint samplerYcbcrConversionRequestCount;
		public uint surfaceRequestCount;
		public uint swapchainRequestCount;
		public uint displayModeRequestCount;
		public uint subpassDescriptionRequestCount;
		public uint attachmentDescriptionRequestCount;
		public uint descriptorSetLayoutBindingRequestCount;
		public uint descriptorSetLayoutBindingLimit;
		public uint maxImageViewMipLevels;
		public uint maxImageViewArrayLayers;
		public uint maxLayeredImageViewMipLevels;
		public uint maxOcclusionQueriesPerPool;
		public uint maxPipelineStatisticsQueriesPerPool;
		public uint maxTimestampQueriesPerPool;
		public uint maxImmutableSamplersPerDescriptorSetLayout;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCommandPoolMemoryReservationCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong commandPoolReservedSize;
		public uint commandPoolMaxCommandBuffers;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCommandPoolMemoryConsumption
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong commandPoolAllocated;
		public ulong commandPoolReservedSize;
		public ulong commandBufferAllocated;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVulkanSC10Features
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderAtomicInstructions;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePrimitivesGeneratedQueryFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 primitivesGeneratedQuery;
		public VkBool32 primitivesGeneratedQueryWithRasterizerDiscard;
		public VkBool32 primitivesGeneratedQueryWithNonZeroStreams;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceLegacyDitheringFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 legacyDithering;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMultisampledRenderToSingleSampledFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 multisampledRenderToSingleSampled;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSurfaceCapabilitiesPresentId2KHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 presentId2Supported;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSurfaceCapabilitiesPresentWait2KHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 presentWait2Supported;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSubpassResolvePerformanceQueryEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 optimal;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMultisampledRenderToSingleSampledInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 multisampledRenderToSingleSampledEnable;
		public VkSampleCountFlags rasterizationSamples;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMultisampledRenderToSwapchainFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 multisampledRenderToSwapchain;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePipelineProtectedAccessFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 pipelineProtectedAccess;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkQueueFamilyVideoPropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoCodecOperationFlagsKHR videoCodecOperations;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkQueueFamilyQueryResultStatusPropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 queryResultStatusSupport;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoProfileListInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint profileCount;
		public VkVideoProfileInfoKHR* pProfiles;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVideoFormatInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageUsageFlags imageUsage;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoFormatPropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFormat format;
		public VkComponentMapping componentMapping;
		public VkImageCreateFlags imageCreateFlags;
		public VkImageType imageType;
		public VkImageTiling imageTiling;
		public VkImageUsageFlags imageUsageFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeQuantizationMapCapabilitiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExtent2D maxQuantizationMapExtent;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH264QuantizationMapCapabilitiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public int minQpDelta;
		public int maxQpDelta;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH265QuantizationMapCapabilitiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public int minQpDelta;
		public int maxQpDelta;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeAV1QuantizationMapCapabilitiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public int minQIndexDelta;
		public int maxQIndexDelta;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoFormatQuantizationMapPropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExtent2D quantizationMapTexelSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoFormatH265QuantizationMapPropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoEncodeH265CtbSizeFlagsKHR compatibleCtbSizes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoFormatAV1QuantizationMapPropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoEncodeAV1SuperblockSizeFlagsKHR compatibleSuperblockSizes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoProfileInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoCodecOperationFlagsKHR videoCodecOperation;
		public VkVideoChromaSubsamplingFlagsKHR chromaSubsampling;
		public VkVideoComponentBitDepthFlagsKHR lumaBitDepth;
		public VkVideoComponentBitDepthFlagsKHR chromaBitDepth;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoCapabilitiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoCapabilityFlagsKHR flags;
		public ulong minBitstreamBufferOffsetAlignment;
		public ulong minBitstreamBufferSizeAlignment;
		public VkExtent2D pictureAccessGranularity;
		public VkExtent2D minCodedExtent;
		public VkExtent2D maxCodedExtent;
		public uint maxDpbSlots;
		public uint maxActiveReferencePictures;
		public VkExtensionProperties stdHeaderVersion;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoSessionMemoryRequirementsKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint memoryBindIndex;
		public VkMemoryRequirements memoryRequirements;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBindVideoSessionMemoryInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint memoryBindIndex;
		public VkDeviceMemory memory;
		public ulong memoryOffset;
		public ulong memorySize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoPictureResourceInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkOffset2D codedOffset;
		public VkExtent2D codedExtent;
		public uint baseArrayLayer;
		public VkImageView imageViewBinding;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoReferenceSlotInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public int slotIndex;
		public VkVideoPictureResourceInfoKHR* pPictureResource;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoDecodeCapabilitiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoDecodeCapabilityFlagsKHR flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoDecodeUsageInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoDecodeUsageFlagsKHR videoUsageHints;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoDecodeInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public VkBuffer srcBuffer;
		public ulong srcBufferOffset;
		public ulong srcBufferRange;
		public VkVideoPictureResourceInfoKHR dstPictureResource;
		public VkVideoReferenceSlotInfoKHR* pSetupReferenceSlot;
		public uint referenceSlotCount;
		public VkVideoReferenceSlotInfoKHR* pReferenceSlots;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVideoMaintenance1FeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 videoMaintenance1;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVideoMaintenance2FeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 videoMaintenance2;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoInlineQueryInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkQueryPool queryPool;
		public uint firstQuery;
		public uint queryCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoDecodeH264ProfileInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr stdProfileIdc;
		public VkVideoDecodeH264PictureLayoutFlagsKHR pictureLayout;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoDecodeH264CapabilitiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr maxLevelIdc;
		public VkOffset2D fieldOffsetGranularity;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoDecodeH264SessionParametersAddInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint stdSPSCount;
		public IntPtr pStdSPSs;
		public uint stdPPSCount;
		public IntPtr pStdPPSs;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoDecodeH264SessionParametersCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxStdSPSCount;
		public uint maxStdPPSCount;
		public VkVideoDecodeH264SessionParametersAddInfoKHR* pParametersAddInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoDecodeH264InlineSessionParametersInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr pStdSPS;
		public IntPtr pStdPPS;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoDecodeH264PictureInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr pStdPictureInfo;
		public uint sliceCount;
		public uint* pSliceOffsets;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoDecodeH264DpbSlotInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr pStdReferenceInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoDecodeH265ProfileInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr stdProfileIdc;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoDecodeH265CapabilitiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr maxLevelIdc;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoDecodeH265SessionParametersAddInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint stdVPSCount;
		public IntPtr pStdVPSs;
		public uint stdSPSCount;
		public IntPtr pStdSPSs;
		public uint stdPPSCount;
		public IntPtr pStdPPSs;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoDecodeH265SessionParametersCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxStdVPSCount;
		public uint maxStdSPSCount;
		public uint maxStdPPSCount;
		public VkVideoDecodeH265SessionParametersAddInfoKHR* pParametersAddInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoDecodeH265InlineSessionParametersInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr pStdVPS;
		public IntPtr pStdSPS;
		public IntPtr pStdPPS;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoDecodeH265PictureInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr pStdPictureInfo;
		public uint sliceSegmentCount;
		public uint* pSliceSegmentOffsets;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoDecodeH265DpbSlotInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr pStdReferenceInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVideoDecodeVP9FeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 videoDecodeVP9;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoDecodeVP9ProfileInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr stdProfile;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoDecodeVP9CapabilitiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr maxLevel;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoDecodeVP9PictureInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr pStdPictureInfo;
		public fixed int referenceNameSlotIndices[(int)VulkanNative.VK_MAX_VIDEO_VP9_REFERENCES_PER_FRAME_KHR];
		public uint uncompressedHeaderOffset;
		public uint compressedHeaderOffset;
		public uint tilesOffset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoDecodeAV1ProfileInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr stdProfile;
		public VkBool32 filmGrainSupport;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoDecodeAV1CapabilitiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr maxLevel;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoDecodeAV1SessionParametersCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr pStdSequenceHeader;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoDecodeAV1InlineSessionParametersInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr pStdSequenceHeader;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoDecodeAV1PictureInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr pStdPictureInfo;
		public fixed int referenceNameSlotIndices[(int)VulkanNative.VK_MAX_VIDEO_AV1_REFERENCES_PER_FRAME_KHR];
		public uint frameHeaderOffset;
		public uint tileCount;
		public uint* pTileOffsets;
		public uint* pTileSizes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoDecodeAV1DpbSlotInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr pStdReferenceInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoSessionCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint queueFamilyIndex;
		public VkVideoSessionCreateFlagsKHR flags;
		public VkVideoProfileInfoKHR* pVideoProfile;
		public VkFormat pictureFormat;
		public VkExtent2D maxCodedExtent;
		public VkFormat referencePictureFormat;
		public uint maxDpbSlots;
		public uint maxActiveReferencePictures;
		public VkExtensionProperties* pStdHeaderVersion;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoSessionParametersCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoSessionParametersCreateFlagsKHR flags;
		public VkVideoSessionParametersKHR videoSessionParametersTemplate;
		public VkVideoSessionKHR videoSession;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoSessionParametersUpdateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint updateSequenceCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeSessionParametersGetInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoSessionParametersKHR videoSessionParameters;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeSessionParametersFeedbackInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 hasOverrides;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoBeginCodingInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public VkVideoSessionKHR videoSession;
		public VkVideoSessionParametersKHR videoSessionParameters;
		public uint referenceSlotCount;
		public VkVideoReferenceSlotInfoKHR* pReferenceSlots;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEndCodingInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoCodingControlInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoCodingControlFlagsKHR flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeUsageInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoEncodeUsageFlagsKHR videoUsageHints;
		public VkVideoEncodeContentFlagsKHR videoContentHints;
		public VkVideoEncodeTuningModeKHR tuningMode;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoEncodeFlagsKHR flags;
		public VkBuffer dstBuffer;
		public ulong dstBufferOffset;
		public ulong dstBufferRange;
		public VkVideoPictureResourceInfoKHR srcPictureResource;
		public VkVideoReferenceSlotInfoKHR* pSetupReferenceSlot;
		public uint referenceSlotCount;
		public VkVideoReferenceSlotInfoKHR* pReferenceSlots;
		public uint precedingExternallyEncodedBytes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeQuantizationMapInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageView quantizationMap;
		public VkExtent2D quantizationMapExtent;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeQuantizationMapSessionParametersCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExtent2D quantizationMapTexelSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVideoEncodeQuantizationMapFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 videoEncodeQuantizationMap;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVideoEncodeRateLimitedQuantizationMapFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 videoEncodeRateLimitedQuantizationMap;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeRateLimitedQuantizationMapCapabilitiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoEncodeRateLimitedQuantizationMapFlagsNV rateLimitedDeltaFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeRateLimitedQuantizationMapInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 rateLimited;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkQueryPoolVideoEncodeFeedbackCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoEncodeFeedbackFlagsKHR encodeFeedbackFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeQualityLevelInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint qualityLevel;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVideoEncodeQualityLevelInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoProfileInfoKHR* pVideoProfile;
		public uint qualityLevel;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeQualityLevelPropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoEncodeRateControlModeFlagsKHR preferredRateControlMode;
		public uint preferredRateControlLayerCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeRateControlInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public VkVideoEncodeRateControlModeFlagsKHR rateControlMode;
		public uint layerCount;
		public VkVideoEncodeRateControlLayerInfoKHR* pLayers;
		public uint virtualBufferSizeInMs;
		public uint initialVirtualBufferSizeInMs;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeRateControlLayerInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong averageBitrate;
		public ulong maxBitrate;
		public uint frameRateNumerator;
		public uint frameRateDenominator;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeCapabilitiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoEncodeCapabilityFlagsKHR flags;
		public VkVideoEncodeRateControlModeFlagsKHR rateControlModes;
		public uint maxRateControlLayers;
		public ulong maxBitrate;
		public uint maxQualityLevels;
		public VkExtent2D encodeInputPictureGranularity;
		public VkVideoEncodeFeedbackFlagsKHR supportedEncodeFeedbackFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVideoEncodeFeedback2FeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 videoEncodeFeedback2;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeFeedback2CapabilitiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxPerPartitionFeedbackEntries;
		public VkVideoEncodePerPartitionFeedbackFlagsKHR supportedPerPartitionEncodeFeedbackFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkQueryPoolVideoEncodePerPartitionFeedbackCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxPerPartitionFeedbackEntries;
		public VkVideoEncodePerPartitionFeedbackFlagsKHR perPartitionEncodeFeedbackFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH264CapabilitiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoEncodeH264CapabilityFlagsKHR flags;
		public IntPtr maxLevelIdc;
		public uint maxSliceCount;
		public uint maxPPictureL0ReferenceCount;
		public uint maxBPictureL0ReferenceCount;
		public uint maxL1ReferenceCount;
		public uint maxTemporalLayerCount;
		public VkBool32 expectDyadicTemporalLayerPattern;
		public int minQp;
		public int maxQp;
		public VkBool32 prefersGopRemainingFrames;
		public VkBool32 requiresGopRemainingFrames;
		public VkVideoEncodeH264StdFlagsKHR stdSyntaxFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH264QualityLevelPropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoEncodeH264RateControlFlagsKHR preferredRateControlFlags;
		public uint preferredGopFrameCount;
		public uint preferredIdrPeriod;
		public uint preferredConsecutiveBFrameCount;
		public uint preferredTemporalLayerCount;
		public VkVideoEncodeH264QpKHR preferredConstantQp;
		public uint preferredMaxL0ReferenceCount;
		public uint preferredMaxL1ReferenceCount;
		public VkBool32 preferredStdEntropyCodingModeFlag;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH264SessionCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 useMaxLevelIdc;
		public IntPtr maxLevelIdc;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH264SessionParametersAddInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint stdSPSCount;
		public IntPtr pStdSPSs;
		public uint stdPPSCount;
		public IntPtr pStdPPSs;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH264SessionParametersCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxStdSPSCount;
		public uint maxStdPPSCount;
		public VkVideoEncodeH264SessionParametersAddInfoKHR* pParametersAddInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH264SessionParametersGetInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 writeStdSPS;
		public VkBool32 writeStdPPS;
		public uint stdSPSId;
		public uint stdPPSId;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH264SessionParametersFeedbackInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 hasStdSPSOverrides;
		public VkBool32 hasStdPPSOverrides;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH264DpbSlotInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr pStdReferenceInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH264PictureInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint naluSliceEntryCount;
		public VkVideoEncodeH264NaluSliceInfoKHR* pNaluSliceEntries;
		public IntPtr pStdPictureInfo;
		public VkBool32 generatePrefixNalu;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH264ProfileInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr stdProfileIdc;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH264NaluSliceInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public int constantQp;
		public IntPtr pStdSliceHeader;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH264RateControlInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoEncodeH264RateControlFlagsKHR flags;
		public uint gopFrameCount;
		public uint idrPeriod;
		public uint consecutiveBFrameCount;
		public uint temporalLayerCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH264QpKHR
	{
		public int qpI;
		public int qpP;
		public int qpB;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH264FrameSizeKHR
	{
		public uint frameISize;
		public uint framePSize;
		public uint frameBSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH264GopRemainingFrameInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 useGopRemainingFrames;
		public uint gopRemainingI;
		public uint gopRemainingP;
		public uint gopRemainingB;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH264RateControlLayerInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 useMinQp;
		public VkVideoEncodeH264QpKHR minQp;
		public VkBool32 useMaxQp;
		public VkVideoEncodeH264QpKHR maxQp;
		public VkBool32 useMaxFrameSize;
		public VkVideoEncodeH264FrameSizeKHR maxFrameSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH265CapabilitiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoEncodeH265CapabilityFlagsKHR flags;
		public IntPtr maxLevelIdc;
		public uint maxSliceSegmentCount;
		public VkExtent2D maxTiles;
		public VkVideoEncodeH265CtbSizeFlagsKHR ctbSizes;
		public VkVideoEncodeH265TransformBlockSizeFlagsKHR transformBlockSizes;
		public uint maxPPictureL0ReferenceCount;
		public uint maxBPictureL0ReferenceCount;
		public uint maxL1ReferenceCount;
		public uint maxSubLayerCount;
		public VkBool32 expectDyadicTemporalSubLayerPattern;
		public int minQp;
		public int maxQp;
		public VkBool32 prefersGopRemainingFrames;
		public VkBool32 requiresGopRemainingFrames;
		public VkVideoEncodeH265StdFlagsKHR stdSyntaxFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH265QualityLevelPropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoEncodeH265RateControlFlagsKHR preferredRateControlFlags;
		public uint preferredGopFrameCount;
		public uint preferredIdrPeriod;
		public uint preferredConsecutiveBFrameCount;
		public uint preferredSubLayerCount;
		public VkVideoEncodeH265QpKHR preferredConstantQp;
		public uint preferredMaxL0ReferenceCount;
		public uint preferredMaxL1ReferenceCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH265SessionCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 useMaxLevelIdc;
		public IntPtr maxLevelIdc;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH265SessionParametersAddInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint stdVPSCount;
		public IntPtr pStdVPSs;
		public uint stdSPSCount;
		public IntPtr pStdSPSs;
		public uint stdPPSCount;
		public IntPtr pStdPPSs;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH265SessionParametersCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxStdVPSCount;
		public uint maxStdSPSCount;
		public uint maxStdPPSCount;
		public VkVideoEncodeH265SessionParametersAddInfoKHR* pParametersAddInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH265SessionParametersGetInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 writeStdVPS;
		public VkBool32 writeStdSPS;
		public VkBool32 writeStdPPS;
		public uint stdVPSId;
		public uint stdSPSId;
		public uint stdPPSId;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH265SessionParametersFeedbackInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 hasStdVPSOverrides;
		public VkBool32 hasStdSPSOverrides;
		public VkBool32 hasStdPPSOverrides;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH265PictureInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint naluSliceSegmentEntryCount;
		public VkVideoEncodeH265NaluSliceSegmentInfoKHR* pNaluSliceSegmentEntries;
		public IntPtr pStdPictureInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH265NaluSliceSegmentInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public int constantQp;
		public IntPtr pStdSliceSegmentHeader;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH265RateControlInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoEncodeH265RateControlFlagsKHR flags;
		public uint gopFrameCount;
		public uint idrPeriod;
		public uint consecutiveBFrameCount;
		public uint subLayerCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH265QpKHR
	{
		public int qpI;
		public int qpP;
		public int qpB;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH265FrameSizeKHR
	{
		public uint frameISize;
		public uint framePSize;
		public uint frameBSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH265GopRemainingFrameInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 useGopRemainingFrames;
		public uint gopRemainingI;
		public uint gopRemainingP;
		public uint gopRemainingB;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH265RateControlLayerInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 useMinQp;
		public VkVideoEncodeH265QpKHR minQp;
		public VkBool32 useMaxQp;
		public VkVideoEncodeH265QpKHR maxQp;
		public VkBool32 useMaxFrameSize;
		public VkVideoEncodeH265FrameSizeKHR maxFrameSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH265ProfileInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr stdProfileIdc;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeH265DpbSlotInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr pStdReferenceInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeAV1CapabilitiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoEncodeAV1CapabilityFlagsKHR flags;
		public IntPtr maxLevel;
		public VkExtent2D codedPictureAlignment;
		public VkExtent2D maxTiles;
		public VkExtent2D minTileSize;
		public VkExtent2D maxTileSize;
		public VkVideoEncodeAV1SuperblockSizeFlagsKHR superblockSizes;
		public uint maxSingleReferenceCount;
		public uint singleReferenceNameMask;
		public uint maxUnidirectionalCompoundReferenceCount;
		public uint maxUnidirectionalCompoundGroup1ReferenceCount;
		public uint unidirectionalCompoundReferenceNameMask;
		public uint maxBidirectionalCompoundReferenceCount;
		public uint maxBidirectionalCompoundGroup1ReferenceCount;
		public uint maxBidirectionalCompoundGroup2ReferenceCount;
		public uint bidirectionalCompoundReferenceNameMask;
		public uint maxTemporalLayerCount;
		public uint maxSpatialLayerCount;
		public uint maxOperatingPoints;
		public uint minQIndex;
		public uint maxQIndex;
		public VkBool32 prefersGopRemainingFrames;
		public VkBool32 requiresGopRemainingFrames;
		public VkVideoEncodeAV1StdFlagsKHR stdSyntaxFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeAV1QualityLevelPropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoEncodeAV1RateControlFlagsKHR preferredRateControlFlags;
		public uint preferredGopFrameCount;
		public uint preferredKeyFramePeriod;
		public uint preferredConsecutiveBipredictiveFrameCount;
		public uint preferredTemporalLayerCount;
		public VkVideoEncodeAV1QIndexKHR preferredConstantQIndex;
		public uint preferredMaxSingleReferenceCount;
		public uint preferredSingleReferenceNameMask;
		public uint preferredMaxUnidirectionalCompoundReferenceCount;
		public uint preferredMaxUnidirectionalCompoundGroup1ReferenceCount;
		public uint preferredUnidirectionalCompoundReferenceNameMask;
		public uint preferredMaxBidirectionalCompoundReferenceCount;
		public uint preferredMaxBidirectionalCompoundGroup1ReferenceCount;
		public uint preferredMaxBidirectionalCompoundGroup2ReferenceCount;
		public uint preferredBidirectionalCompoundReferenceNameMask;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVideoEncodeAV1FeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 videoEncodeAV1;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeAV1SessionCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 useMaxLevel;
		public IntPtr maxLevel;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeAV1SessionParametersCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr pStdSequenceHeader;
		public IntPtr pStdDecoderModelInfo;
		public uint stdOperatingPointCount;
		public IntPtr pStdOperatingPoints;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeAV1DpbSlotInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr pStdReferenceInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeAV1PictureInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoEncodeAV1PredictionModeKHR predictionMode;
		public VkVideoEncodeAV1RateControlGroupKHR rateControlGroup;
		public uint constantQIndex;
		public IntPtr pStdPictureInfo;
		public fixed int referenceNameSlotIndices[(int)VulkanNative.VK_MAX_VIDEO_AV1_REFERENCES_PER_FRAME_KHR];
		public VkBool32 primaryReferenceCdfOnly;
		public VkBool32 generateObuExtensionHeader;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeAV1ProfileInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr stdProfile;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeAV1RateControlInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoEncodeAV1RateControlFlagsKHR flags;
		public uint gopFrameCount;
		public uint keyFramePeriod;
		public uint consecutiveBipredictiveFrameCount;
		public uint temporalLayerCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeAV1QIndexKHR
	{
		public uint intraQIndex;
		public uint predictiveQIndex;
		public uint bipredictiveQIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeAV1FrameSizeKHR
	{
		public uint intraFrameSize;
		public uint predictiveFrameSize;
		public uint bipredictiveFrameSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeAV1GopRemainingFrameInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 useGopRemainingFrames;
		public uint gopRemainingIntra;
		public uint gopRemainingPredictive;
		public uint gopRemainingBipredictive;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeAV1RateControlLayerInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 useMinQIndex;
		public VkVideoEncodeAV1QIndexKHR minQIndex;
		public VkBool32 useMaxQIndex;
		public VkVideoEncodeAV1QIndexKHR maxQIndex;
		public VkBool32 useMaxFrameSize;
		public VkVideoEncodeAV1FrameSizeKHR maxFrameSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceInheritedViewportScissorFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 inheritedViewportScissor2D;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCommandBufferInheritanceViewportScissorInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 viewportScissor2D;
		public uint viewportDepthCount;
		public VkViewport* pViewportDepths;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceYcbcr2Plane444FormatsFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 ycbcr2plane444Formats;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceProvokingVertexFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 provokingVertexLast;
		public VkBool32 transformFeedbackPreservesProvokingVertex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceProvokingVertexPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 provokingVertexModePerPipeline;
		public VkBool32 transformFeedbackPreservesTriangleFanProvokingVertex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineRasterizationProvokingVertexStateCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkProvokingVertexModeEXT provokingVertexMode;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeIntraRefreshCapabilitiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoEncodeIntraRefreshModeFlagsKHR intraRefreshModes;
		public uint maxIntraRefreshCycleDuration;
		public uint maxIntraRefreshActiveReferencePictures;
		public VkBool32 partitionIndependentIntraRefreshRegions;
		public VkBool32 nonRectangularIntraRefreshRegions;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeSessionIntraRefreshCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoEncodeIntraRefreshModeFlagsKHR intraRefreshMode;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeIntraRefreshInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint intraRefreshCycleDuration;
		public uint intraRefreshIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoReferenceIntraRefreshInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint dirtyIntraRefreshRegions;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVideoEncodeIntraRefreshFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 videoEncodeIntraRefresh;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVideoEncodeDownsampledPicturesFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 videoEncodeDownsampledPictures;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeDownsampledPicturesCapabilitiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoEncodeDownsampledPicturesCapabilityFlagsNV flags;
		public VkVideoEncodeDownsampledReferenceSourceFlagsNV supportedReferenceSources;
		public VkExtent2D minEncodeInputCodedExtent;
		public VkVideoEncodeDownsampleFactorFlagsNV supportedDownsampleFactors;
		public VkVideoEncodeDownsampledPictureComponentFlagsNV requiredComponents;
		public VkExtent2D downsampledPictureGranularity;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeQualityLevelDownsampledPicturesPropertiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 prefersDownsampledPictures;
		public VkVideoEncodeDownsampledReferenceSourceFlagsNV preferredReferenceSource;
		public VkVideoEncodeDownsampleFactorFlagsNV usedDownsampleFactors;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeDownsampledPicturesInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoEncodeDownsampleFactorFlagsNV downsampleFactors;
		public uint downsampledInputPictureCount;
		public VkVideoPictureResourceInfoKHR* pDownsampledInputPictures;
		public VkVideoEncodeDownsamplingFilterClassNV filterClass;
		public VkVideoEncodeDownsampledReferenceSourceFlagsNV referenceSource;
		public VkVideoEncodeDownsampledPictureComponentFlagsNV components;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeDownsampledPicturesSessionCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoEncodeDownsampleFactorFlagsNV downsampleFactors;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeDownsampledPictureImageCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoEncodeDownsampleFactorFlagsNV downsampleFactors;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCuModuleCreateInfoNVX
	{
		public VkStructureType sType;
		public void* pNext;
		public UIntPtr dataSize;
		public void* pData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCuModuleTexturingModeCreateInfoNVX
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 use64bitTexturing;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCuFunctionCreateInfoNVX
	{
		public VkStructureType sType;
		public void* pNext;
		public VkCuModuleNVX module;
		public byte* pName;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCuLaunchInfoNVX
	{
		public VkStructureType sType;
		public void* pNext;
		public VkCuFunctionNVX function;
		public uint gridDimX;
		public uint gridDimY;
		public uint gridDimZ;
		public uint blockDimX;
		public uint blockDimY;
		public uint blockDimZ;
		public uint sharedMemBytes;
		public UIntPtr paramCount;
		public void* pParams;
		public UIntPtr extraCount;
		public void* pExtras;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDescriptorBufferFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 descriptorBuffer;
		public VkBool32 descriptorBufferCaptureReplay;
		public VkBool32 descriptorBufferImageLayoutIgnored;
		public VkBool32 descriptorBufferPushDescriptors;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDescriptorBufferPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 combinedImageSamplerDescriptorSingleArray;
		public VkBool32 bufferlessPushDescriptors;
		public VkBool32 allowSamplerImageViewPostSubmitCreation;
		public ulong descriptorBufferOffsetAlignment;
		public uint maxDescriptorBufferBindings;
		public uint maxResourceDescriptorBufferBindings;
		public uint maxSamplerDescriptorBufferBindings;
		public uint maxEmbeddedImmutableSamplerBindings;
		public uint maxEmbeddedImmutableSamplers;
		public UIntPtr bufferCaptureReplayDescriptorDataSize;
		public UIntPtr imageCaptureReplayDescriptorDataSize;
		public UIntPtr imageViewCaptureReplayDescriptorDataSize;
		public UIntPtr samplerCaptureReplayDescriptorDataSize;
		public UIntPtr accelerationStructureCaptureReplayDescriptorDataSize;
		public UIntPtr samplerDescriptorSize;
		public UIntPtr combinedImageSamplerDescriptorSize;
		public UIntPtr sampledImageDescriptorSize;
		public UIntPtr storageImageDescriptorSize;
		public UIntPtr uniformTexelBufferDescriptorSize;
		public UIntPtr robustUniformTexelBufferDescriptorSize;
		public UIntPtr storageTexelBufferDescriptorSize;
		public UIntPtr robustStorageTexelBufferDescriptorSize;
		public UIntPtr uniformBufferDescriptorSize;
		public UIntPtr robustUniformBufferDescriptorSize;
		public UIntPtr storageBufferDescriptorSize;
		public UIntPtr robustStorageBufferDescriptorSize;
		public UIntPtr inputAttachmentDescriptorSize;
		public UIntPtr accelerationStructureDescriptorSize;
		public ulong maxSamplerDescriptorBufferRange;
		public ulong maxResourceDescriptorBufferRange;
		public ulong samplerDescriptorBufferAddressSpaceSize;
		public ulong resourceDescriptorBufferAddressSpaceSize;
		public ulong descriptorBufferAddressSpaceSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDescriptorBufferDensityMapPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public UIntPtr combinedImageSamplerDensityMapDescriptorSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorAddressInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong address;
		public ulong range;
		public VkFormat format;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorBufferBindingInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong address;
		public VkBufferUsageFlags usage;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorBufferBindingPushDescriptorBufferHandleEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBuffer buffer;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorGetInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDescriptorType type;
		public VkDescriptorDataEXT data;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBufferCaptureDescriptorDataInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBuffer buffer;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageCaptureDescriptorDataInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImage image;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageViewCaptureDescriptorDataInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageView imageView;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSamplerCaptureDescriptorDataInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSampler sampler;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAccelerationStructureCaptureDescriptorDataInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkAccelerationStructureKHR accelerationStructure;
		public VkAccelerationStructureNV accelerationStructureNV;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkOpaqueCaptureDescriptorDataCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public void* opaqueCaptureDescriptorData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderIntegerDotProductFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderIntegerDotProduct;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderIntegerDotProductProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 integerDotProduct8BitUnsignedAccelerated;
		public VkBool32 integerDotProduct8BitSignedAccelerated;
		public VkBool32 integerDotProduct8BitMixedSignednessAccelerated;
		public VkBool32 integerDotProduct4x8BitPackedUnsignedAccelerated;
		public VkBool32 integerDotProduct4x8BitPackedSignedAccelerated;
		public VkBool32 integerDotProduct4x8BitPackedMixedSignednessAccelerated;
		public VkBool32 integerDotProduct16BitUnsignedAccelerated;
		public VkBool32 integerDotProduct16BitSignedAccelerated;
		public VkBool32 integerDotProduct16BitMixedSignednessAccelerated;
		public VkBool32 integerDotProduct32BitUnsignedAccelerated;
		public VkBool32 integerDotProduct32BitSignedAccelerated;
		public VkBool32 integerDotProduct32BitMixedSignednessAccelerated;
		public VkBool32 integerDotProduct64BitUnsignedAccelerated;
		public VkBool32 integerDotProduct64BitSignedAccelerated;
		public VkBool32 integerDotProduct64BitMixedSignednessAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating8BitUnsignedAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating8BitSignedAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating8BitMixedSignednessAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating4x8BitPackedUnsignedAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating4x8BitPackedSignedAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating4x8BitPackedMixedSignednessAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating16BitUnsignedAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating16BitSignedAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating16BitMixedSignednessAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating32BitUnsignedAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating32BitSignedAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating32BitMixedSignednessAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating64BitUnsignedAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating64BitSignedAccelerated;
		public VkBool32 integerDotProductAccumulatingSaturating64BitMixedSignednessAccelerated;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDrmPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 hasPrimary;
		public VkBool32 hasRender;
		public long primaryMajor;
		public long primaryMinor;
		public long renderMajor;
		public long renderMinor;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceFragmentShaderBarycentricFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 fragmentShaderBarycentric;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceFragmentShaderBarycentricPropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 triStripVertexOrderIndependentOfProvokingVertex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderFmaFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderFmaFloat16;
		public VkBool32 shaderFmaFloat32;
		public VkBool32 shaderFmaFloat64;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceRayTracingMotionBlurFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 rayTracingMotionBlur;
		public VkBool32 rayTracingMotionBlurPipelineTraceRaysIndirect;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceRayTracingValidationFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 rayTracingValidation;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceRayTracingLinearSweptSpheresFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 spheres;
		public VkBool32 linearSweptSpheres;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAccelerationStructureGeometryMotionTrianglesDataNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceOrHostAddressConstKHR vertexData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAccelerationStructureMotionInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxInstances;
		public uint flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSRTDataNV
	{
		public float sx;
		public float a;
		public float b;
		public float pvx;
		public float sy;
		public float c;
		public float pvy;
		public float sz;
		public float pvz;
		public float qx;
		public float qy;
		public float qz;
		public float qw;
		public float tx;
		public float ty;
		public float tz;
	}

	[StructLayout(LayoutKind.Explicit)]
	public unsafe partial struct VkAccelerationStructureSRTMotionInstanceNV
	{
		[FieldOffset(0)]
		public VkSRTDataNV transformT0;
		[FieldOffset(64)]
		public VkSRTDataNV transformT1;
		[FieldOffset(128)]
		public uint instanceCustomIndex;
		[FieldOffset(131)]
		public uint mask;
		[FieldOffset(132)]
		public uint instanceShaderBindingTableRecordOffset;
		[FieldOffset(135)]
		public VkGeometryInstanceFlagsKHR flags;
		[FieldOffset(136)]
		public ulong accelerationStructureReference;
	}

	[StructLayout(LayoutKind.Explicit)]
	public unsafe partial struct VkAccelerationStructureMatrixMotionInstanceNV
	{
		[FieldOffset(0)]
		public VkTransformMatrixKHR transformT0;
		[FieldOffset(48)]
		public VkTransformMatrixKHR transformT1;
		[FieldOffset(96)]
		public uint instanceCustomIndex;
		[FieldOffset(99)]
		public uint mask;
		[FieldOffset(100)]
		public uint instanceShaderBindingTableRecordOffset;
		[FieldOffset(103)]
		public VkGeometryInstanceFlagsKHR flags;
		[FieldOffset(104)]
		public ulong accelerationStructureReference;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAccelerationStructureMotionInstanceNV
	{
		public VkAccelerationStructureMotionInstanceTypeNV type;
		public uint flags;
		public VkAccelerationStructureMotionInstanceDataNV data;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryGetRemoteAddressInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceMemory memory;
		public VkExternalMemoryHandleTypeFlags handleType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImportMemoryBufferCollectionFUCHSIA
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBufferCollectionFUCHSIA collection;
		public uint index;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBufferCollectionImageCreateInfoFUCHSIA
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBufferCollectionFUCHSIA collection;
		public uint index;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBufferCollectionBufferCreateInfoFUCHSIA
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBufferCollectionFUCHSIA collection;
		public uint index;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBufferCollectionCreateInfoFUCHSIA
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr collectionToken;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBufferCollectionPropertiesFUCHSIA
	{
		public VkStructureType sType;
		public void* pNext;
		public uint memoryTypeBits;
		public uint bufferCount;
		public uint createInfoIndex;
		public ulong sysmemPixelFormat;
		public VkFormatFeatureFlags formatFeatures;
		public VkSysmemColorSpaceFUCHSIA sysmemColorSpaceIndex;
		public VkComponentMapping samplerYcbcrConversionComponents;
		public VkSamplerYcbcrModelConversion suggestedYcbcrModel;
		public VkSamplerYcbcrRange suggestedYcbcrRange;
		public VkChromaLocation suggestedXChromaOffset;
		public VkChromaLocation suggestedYChromaOffset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBufferConstraintsInfoFUCHSIA
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBufferCreateInfo createInfo;
		public VkFormatFeatureFlags requiredFormatFeatures;
		public VkBufferCollectionConstraintsInfoFUCHSIA bufferCollectionConstraints;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSysmemColorSpaceFUCHSIA
	{
		public VkStructureType sType;
		public void* pNext;
		public uint colorSpace;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageFormatConstraintsInfoFUCHSIA
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageCreateInfo imageCreateInfo;
		public VkFormatFeatureFlags requiredFormatFeatures;
		public uint flags;
		public ulong sysmemPixelFormat;
		public uint colorSpaceCount;
		public VkSysmemColorSpaceFUCHSIA* pColorSpaces;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageConstraintsInfoFUCHSIA
	{
		public VkStructureType sType;
		public void* pNext;
		public uint formatConstraintsCount;
		public VkImageFormatConstraintsInfoFUCHSIA* pFormatConstraints;
		public VkBufferCollectionConstraintsInfoFUCHSIA bufferCollectionConstraints;
		public VkImageConstraintsInfoFlagsFUCHSIA flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBufferCollectionConstraintsInfoFUCHSIA
	{
		public VkStructureType sType;
		public void* pNext;
		public uint minBufferCount;
		public uint maxBufferCount;
		public uint minBufferCountForCamping;
		public uint minBufferCountForDedicatedSlack;
		public uint minBufferCountForSharedSlack;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCudaModuleCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public UIntPtr dataSize;
		public void* pData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCudaFunctionCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkCudaModuleNV module;
		public byte* pName;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCudaLaunchInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkCudaFunctionNV function;
		public uint gridDimX;
		public uint gridDimY;
		public uint gridDimZ;
		public uint blockDimX;
		public uint blockDimY;
		public uint blockDimZ;
		public uint sharedMemBytes;
		public UIntPtr paramCount;
		public void* pParams;
		public UIntPtr extraCount;
		public void* pExtras;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceRGBA10X6FormatsFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 formatRgba10x6WithoutYCbCrSampler;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkFormatProperties3
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong linearTilingFeatures;
		public ulong optimalTilingFeatures;
		public ulong bufferFeatures;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkFormatProperties4KHR
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong linearTilingFeatures;
		public ulong optimalTilingFeatures;
		public ulong bufferFeatures;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDrmFormatModifierPropertiesList2EXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint drmFormatModifierCount;
		public VkDrmFormatModifierProperties2EXT* pDrmFormatModifierProperties;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDrmFormatModifierProperties2EXT
	{
		public ulong drmFormatModifier;
		public uint drmFormatModifierPlaneCount;
		public ulong drmFormatModifierTilingFeatures;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAndroidHardwareBufferFormatProperties2ANDROID
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFormat format;
		public ulong externalFormat;
		public ulong formatFeatures;
		public VkComponentMapping samplerYcbcrConversionComponents;
		public VkSamplerYcbcrModelConversion suggestedYcbcrModel;
		public VkSamplerYcbcrRange suggestedYcbcrRange;
		public VkChromaLocation suggestedXChromaOffset;
		public VkChromaLocation suggestedYChromaOffset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineRenderingCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint viewMask;
		public uint colorAttachmentCount;
		public VkFormat* pColorAttachmentFormats;
		public VkFormat depthAttachmentFormat;
		public VkFormat stencilAttachmentFormat;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderingInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkRenderingFlags flags;
		public VkRect2D renderArea;
		public uint layerCount;
		public uint viewMask;
		public uint colorAttachmentCount;
		public VkRenderingAttachmentInfo* pColorAttachments;
		public VkRenderingAttachmentInfo* pDepthAttachment;
		public VkRenderingAttachmentInfo* pStencilAttachment;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderingEndInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderingAttachmentInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageView imageView;
		public VkImageLayout imageLayout;
		public VkResolveModeFlags resolveMode;
		public VkImageView resolveImageView;
		public VkImageLayout resolveImageLayout;
		public VkAttachmentLoadOp loadOp;
		public VkAttachmentStoreOp storeOp;
		public VkClearValue clearValue;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderingFragmentShadingRateAttachmentInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageView imageView;
		public VkImageLayout imageLayout;
		public VkExtent2D shadingRateAttachmentTexelSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderingFragmentDensityMapAttachmentInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageView imageView;
		public VkImageLayout imageLayout;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDynamicRenderingFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 dynamicRendering;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCommandBufferInheritanceRenderingInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkRenderingFlags flags;
		public uint viewMask;
		public uint colorAttachmentCount;
		public VkFormat* pColorAttachmentFormats;
		public VkFormat depthAttachmentFormat;
		public VkFormat stencilAttachmentFormat;
		public VkSampleCountFlags rasterizationSamples;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAttachmentSampleCountInfoAMD
	{
		public VkStructureType sType;
		public void* pNext;
		public uint colorAttachmentCount;
		public VkSampleCountFlags* pColorAttachmentSamples;
		public VkSampleCountFlags depthStencilAttachmentSamples;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMultiviewPerViewAttributesInfoNVX
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 perViewAttributes;
		public VkBool32 perViewAttributesPositionXOnly;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceImageViewMinLodFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 minLod;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageViewMinLodCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public float minLod;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceRasterizationOrderAttachmentAccessFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 rasterizationOrderColorAttachmentAccess;
		public VkBool32 rasterizationOrderDepthAttachmentAccess;
		public VkBool32 rasterizationOrderStencilAttachmentAccess;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceLinearColorAttachmentFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 linearColorAttachment;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceGraphicsPipelineLibraryFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 graphicsPipelineLibrary;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePipelineBinaryFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 pipelineBinaries;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDevicePipelineBinaryInternalCacheControlKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 disableInternalCache;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePipelineBinaryPropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 pipelineBinaryInternalCache;
		public VkBool32 pipelineBinaryInternalCacheControl;
		public VkBool32 pipelineBinaryPrefersInternalCache;
		public VkBool32 pipelineBinaryPrecompiledInternalCache;
		public VkBool32 pipelineBinaryCompressedData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceGraphicsPipelineLibraryPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 graphicsPipelineLibraryFastLinking;
		public VkBool32 graphicsPipelineLibraryIndependentInterpolationDecoration;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkGraphicsPipelineLibraryCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkGraphicsPipelineLibraryFlagsEXT flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDataGraphNeuralAcceleratorStatisticsFeaturesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 dataGraphNeuralAcceleratorStatistics;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDataGraphPipelineNeuralStatisticsCreateInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 allowNeuralStatistics;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDataGraphPipelineSessionNeuralStatisticsCreateInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkNeuralAcceleratorStatisticsModeARM mode;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkTensorExplicitTilingFormatPropertiesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong brick16TilingTensorFeatures;
		public ulong brick8TilingTensorFeatures;
		public ulong brick4TilingTensorFeatures;
		public ulong blockUTilingTensorFeatures;
		public ulong blockU64kTilingTensorFeatures;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkTensorRollingBackingCreateInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public fixed uint wraps[(int)VulkanNative.VK_MAX_TENSOR_CREATE_INFO_ROLLING_BACKING_WRAP_COUNT_ARM];
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDescriptorSetHostMappingFeaturesVALVE
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 descriptorSetHostMapping;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorSetBindingReferenceVALVE
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDescriptorSetLayout descriptorSetLayout;
		public uint binding;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorSetLayoutHostMappingInfoVALVE
	{
		public VkStructureType sType;
		public void* pNext;
		public UIntPtr descriptorOffset;
		public uint descriptorSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceNestedCommandBufferFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 nestedCommandBuffer;
		public VkBool32 nestedCommandBufferRendering;
		public VkBool32 nestedCommandBufferSimultaneousUse;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceNestedCommandBufferPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxCommandBufferNestingLevel;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderModuleIdentifierFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderModuleIdentifier;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderModuleIdentifierPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public fixed byte shaderModuleIdentifierAlgorithmUUID[(int)VulkanNative.VK_UUID_SIZE];
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineShaderStageModuleIdentifierCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint identifierSize;
		public byte* pIdentifier;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkShaderModuleIdentifierEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint identifierSize;
		public fixed byte identifier[(int)VulkanNative.VK_MAX_SHADER_MODULE_IDENTIFIER_SIZE_EXT];
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageCompressionControlEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageCompressionFlagsEXT flags;
		public uint compressionControlPlaneCount;
		public VkImageCompressionFixedRateFlagsEXT* pFixedRateFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceImageCompressionControlFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 imageCompressionControl;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageCompressionPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageCompressionFlagsEXT imageCompressionFlags;
		public VkImageCompressionFixedRateFlagsEXT imageCompressionFixedRateFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceImageCompressionControlSwapchainFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 imageCompressionControlSwapchain;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageSubresource2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageSubresource imageSubresource;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSubresourceLayout2
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSubresourceLayout subresourceLayout;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderPassCreationControlEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 disallowMerging;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderPassCreationFeedbackInfoEXT
	{
		public uint postMergeSubpassCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderPassCreationFeedbackCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkRenderPassCreationFeedbackInfoEXT* pRenderPassFeedback;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderPassSubpassFeedbackInfoEXT
	{
		public VkSubpassMergeStatusEXT subpassMergeStatus;
		public fixed byte description[(int)VulkanNative.VK_MAX_DESCRIPTION_SIZE];
		public uint postMergeIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderPassSubpassFeedbackCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkRenderPassSubpassFeedbackInfoEXT* pSubpassFeedback;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceSubpassMergeFeedbackFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 subpassMergeFeedback;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMicromapBuildInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkMicromapTypeEXT type;
		public VkBuildMicromapFlagsEXT flags;
		public VkBuildMicromapModeEXT mode;
		public VkMicromapEXT dstMicromap;
		public uint usageCountsCount;
		public VkMicromapUsageEXT* pUsageCounts;
		public VkMicromapUsageEXT** ppUsageCounts;
		public VkDeviceOrHostAddressConstKHR data;
		public VkDeviceOrHostAddressKHR scratchData;
		public VkDeviceOrHostAddressConstKHR triangleArray;
		public ulong triangleArrayStride;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAccelerationStructureGeometryMicromapDataKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint usageCountsCount;
		public VkMicromapUsageKHR* pUsageCounts;
		public VkMicromapUsageKHR** ppUsageCounts;
		public ulong data;
		public ulong triangleArray;
		public ulong triangleArrayStride;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMicromapCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkMicromapCreateFlagsEXT createFlags;
		public VkBuffer buffer;
		public ulong offset;
		public ulong size;
		public VkMicromapTypeEXT type;
		public ulong deviceAddress;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMicromapVersionInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public byte* pVersionData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCopyMicromapInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkMicromapEXT src;
		public VkMicromapEXT dst;
		public VkCopyMicromapModeEXT mode;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCopyMicromapToMemoryInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkMicromapEXT src;
		public VkDeviceOrHostAddressKHR dst;
		public VkCopyMicromapModeEXT mode;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCopyMemoryToMicromapInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceOrHostAddressConstKHR src;
		public VkMicromapEXT dst;
		public VkCopyMicromapModeEXT mode;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMicromapBuildSizesInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong micromapSize;
		public ulong buildScratchSize;
		public VkBool32 discardable;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMicromapUsageKHR
	{
		public uint count;
		public uint subdivisionLevel;
		public VkOpacityMicromapFormatKHR format;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMicromapUsageEXT
	{
		public uint count;
		public uint subdivisionLevel;
		public uint format;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMicromapTriangleKHR
	{
		public uint dataOffset;
		public ushort subdivisionLevel;
		public ushort format;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceOpacityMicromapFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 micromap;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceOpacityMicromapFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 micromap;
		public VkBool32 micromapCaptureReplay;
		public VkBool32 micromapHostCommands;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceOpacityMicromapPropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxOpacity2StateSubdivisionLevel;
		public uint maxOpacity4StateSubdivisionLevel;
		public uint maxOpacityLossy4StateSubdivisionLevel;
		public ulong maxMicromapTriangles;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceOpacityMicromapPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxOpacity2StateSubdivisionLevel;
		public uint maxOpacity4StateSubdivisionLevel;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAccelerationStructureTrianglesOpacityMicromapKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkIndexType indexType;
		public ulong indexBuffer;
		public ulong indexStride;
		public uint baseTriangle;
		public VkAccelerationStructureKHR micromap;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAccelerationStructureTrianglesOpacityMicromapEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkIndexType indexType;
		public VkDeviceOrHostAddressConstKHR indexBuffer;
		public ulong indexStride;
		public uint baseTriangle;
		public uint usageCountsCount;
		public VkMicromapUsageEXT* pUsageCounts;
		public VkMicromapUsageEXT** ppUsageCounts;
		public VkMicromapEXT micromap;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDisplacementMicromapFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 displacementMicromap;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDisplacementMicromapPropertiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxDisplacementMicromapSubdivisionLevel;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAccelerationStructureTrianglesDisplacementMicromapNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFormat displacementBiasAndScaleFormat;
		public VkFormat displacementVectorFormat;
		public VkDeviceOrHostAddressConstKHR displacementBiasAndScaleBuffer;
		public ulong displacementBiasAndScaleStride;
		public VkDeviceOrHostAddressConstKHR displacementVectorBuffer;
		public ulong displacementVectorStride;
		public VkDeviceOrHostAddressConstKHR displacedMicromapPrimitiveFlags;
		public ulong displacedMicromapPrimitiveFlagsStride;
		public VkIndexType indexType;
		public VkDeviceOrHostAddressConstKHR indexBuffer;
		public ulong indexStride;
		public uint baseTriangle;
		public uint usageCountsCount;
		public VkMicromapUsageEXT* pUsageCounts;
		public VkMicromapUsageEXT** ppUsageCounts;
		public VkMicromapEXT micromap;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelinePropertiesIdentifierEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public fixed byte pipelineIdentifier[(int)VulkanNative.VK_UUID_SIZE];
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePipelinePropertiesFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 pipelinePropertiesIdentifier;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderEarlyAndLateFragmentTestsFeaturesAMD
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderEarlyAndLateFragmentTests;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderEarlyAndLateFragmentTestsFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderEarlyAndLateFragmentTests;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExternalMemoryAcquireUnmodifiedEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 acquireUnmodifiedMemory;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExportMetalObjectCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExportMetalObjectTypeFlagsEXT exportObjectType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExportMetalObjectsInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExportMetalDeviceInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr mtlDevice;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExportMetalCommandQueueInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkQueue queue;
		public IntPtr mtlCommandQueue;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExportMetalBufferInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceMemory memory;
		public IntPtr mtlBuffer;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImportMetalBufferInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr mtlBuffer;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExportMetalTextureInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImage image;
		public VkImageView imageView;
		public VkBufferView bufferView;
		public VkImageAspectFlags plane;
		public IntPtr mtlTexture;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImportMetalTextureInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageAspectFlags plane;
		public IntPtr mtlTexture;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExportMetalIOSurfaceInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImage image;
		public IntPtr ioSurface;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImportMetalIOSurfaceInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr ioSurface;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExportMetalSharedEventInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSemaphore semaphore;
		public VkEvent vkEvent;
		public IntPtr mtlSharedEvent;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImportMetalSharedEventInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr mtlSharedEvent;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceNonSeamlessCubeMapFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 nonSeamlessCubeMap;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePipelineRobustnessFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 pipelineRobustness;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineRobustnessCreateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipelineRobustnessBufferBehavior storageBuffers;
		public VkPipelineRobustnessBufferBehavior uniformBuffers;
		public VkPipelineRobustnessBufferBehavior vertexInputs;
		public VkPipelineRobustnessImageBehavior images;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePipelineRobustnessProperties
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipelineRobustnessBufferBehavior defaultRobustnessStorageBuffers;
		public VkPipelineRobustnessBufferBehavior defaultRobustnessUniformBuffers;
		public VkPipelineRobustnessBufferBehavior defaultRobustnessVertexInputs;
		public VkPipelineRobustnessImageBehavior defaultRobustnessImages;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageViewSampleWeightCreateInfoQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkOffset2D filterCenter;
		public VkExtent2D filterSize;
		public uint numPhases;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderMultipleWaitQueuesFeaturesQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderMultipleWaitQueues;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderMultipleWaitQueuesPropertiesQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxShaderWaitQueues;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceImageProcessingFeaturesQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 textureSampleWeighted;
		public VkBool32 textureBoxFilter;
		public VkBool32 textureBlockMatch;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceImageProcessingPropertiesQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxWeightFilterPhases;
		public VkExtent2D maxWeightFilterDimension;
		public VkExtent2D maxBlockMatchRegion;
		public VkExtent2D maxBoxFilterBlockSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceTilePropertiesFeaturesQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 tileProperties;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkTilePropertiesQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExtent3D tileSize;
		public VkExtent2D apronSize;
		public VkOffset2D origin;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkTileMemoryBindInfoQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceMemory memory;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceAmigoProfilingFeaturesSEC
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 amigoProfiling;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAmigoProfilingSubmitInfoSEC
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong firstDrawTimestamp;
		public ulong swapBufferTimestamp;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceAttachmentFeedbackLoopLayoutFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 attachmentFeedbackLoopLayout;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAttachmentFeedbackLoopInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 feedbackLoopEnable;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceAddressBindingReportFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 reportAddressBinding;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderingAttachmentFlagsInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkRenderingAttachmentFlagsKHR flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkResolveImageModeInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkResolveImageFlagsKHR flags;
		public VkResolveModeFlags resolveMode;
		public VkResolveModeFlags stencilResolveMode;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceAddressBindingCallbackDataEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceAddressBindingFlagsEXT flags;
		public ulong baseAddress;
		public ulong size;
		public VkDeviceAddressBindingTypeEXT bindingType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceOpticalFlowFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 opticalFlow;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceOpticalFlowPropertiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkOpticalFlowGridSizeFlagsNV supportedOutputGridSizes;
		public VkOpticalFlowGridSizeFlagsNV supportedHintGridSizes;
		public VkBool32 hintSupported;
		public VkBool32 costSupported;
		public VkBool32 bidirectionalFlowSupported;
		public VkBool32 globalFlowSupported;
		public uint minWidth;
		public uint minHeight;
		public uint maxWidth;
		public uint maxHeight;
		public uint maxNumRegionsOfInterest;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkOpticalFlowImageFormatInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkOpticalFlowUsageFlagsNV usage;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkOpticalFlowImageFormatPropertiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFormat format;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkOpticalFlowSessionCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint width;
		public uint height;
		public VkFormat imageFormat;
		public VkFormat flowVectorFormat;
		public VkFormat costFormat;
		public VkOpticalFlowGridSizeFlagsNV outputGridSize;
		public VkOpticalFlowGridSizeFlagsNV hintGridSize;
		public VkOpticalFlowPerformanceLevelNV performanceLevel;
		public VkOpticalFlowSessionCreateFlagsNV flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkOpticalFlowSessionCreatePrivateDataInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint id;
		public uint size;
		public void* pPrivateData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkOpticalFlowExecuteInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkOpticalFlowExecuteFlagsNV flags;
		public uint regionCount;
		public VkRect2D* pRegions;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceFaultFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 deviceFault;
		public VkBool32 deviceFaultVendorBinary;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceApplicationDriverStateFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 applicationDriverState;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceApplicationDriverStatePropertiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public fixed byte driverStateCompatUUID[(int)VulkanNative.VK_UUID_SIZE];
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkApplicationDriverStateRestoreInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public UIntPtr restoreDataSize;
		public void* pRestoreData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceFaultAddressInfoKHR
	{
		public VkDeviceFaultAddressTypeKHR addressType;
		public ulong reportedAddress;
		public ulong addressPrecision;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceFaultVendorInfoKHR
	{
		public fixed byte description[(int)VulkanNative.VK_MAX_DESCRIPTION_SIZE];
		public ulong vendorFaultCode;
		public ulong vendorFaultData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceFaultInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceFaultFlagsKHR flags;
		public ulong groupId;
		public fixed byte description[(int)VulkanNative.VK_MAX_DESCRIPTION_SIZE];
		public VkDeviceFaultAddressInfoKHR faultAddressInfo;
		public VkDeviceFaultAddressInfoKHR instructionAddressInfo;
		public VkDeviceFaultVendorInfoKHR vendorInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceFaultDebugInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint vendorBinarySize;
		public void* pVendorBinaryData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceFaultCountsEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint addressInfoCount;
		public uint vendorInfoCount;
		public ulong vendorBinarySize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceFaultInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public fixed byte description[(int)VulkanNative.VK_MAX_DESCRIPTION_SIZE];
		public VkDeviceFaultAddressInfoKHR* pAddressInfos;
		public VkDeviceFaultVendorInfoKHR* pVendorInfos;
		public void* pVendorBinaryData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceFaultVendorBinaryHeaderVersionOneKHR
	{
		public uint headerSize;
		public VkDeviceFaultVendorBinaryHeaderVersionKHR headerVersion;
		public uint vendorID;
		public uint deviceID;
		public uint driverVersion;
		public fixed byte pipelineCacheUUID[(int)VulkanNative.VK_UUID_SIZE];
		public uint applicationNameOffset;
		public uint applicationVersion;
		public uint engineNameOffset;
		public uint engineVersion;
		public uint apiVersion;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceFaultFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 deviceFault;
		public VkBool32 deviceFaultVendorBinary;
		public VkBool32 deviceFaultReportMasked;
		public VkBool32 deviceFaultDeviceLostOnMasked;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceFaultPropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxDeviceFaultCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePipelineLibraryGroupHandlesFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 pipelineLibraryGroupHandles;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDepthBiasInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public float depthBiasConstantFactor;
		public float depthBiasClamp;
		public float depthBiasSlopeFactor;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDepthBiasRepresentationInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDepthBiasRepresentationEXT depthBiasRepresentation;
		public VkBool32 depthBiasExact;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDecompressMemoryRegionNV
	{
		public ulong srcAddress;
		public ulong dstAddress;
		public ulong compressedSize;
		public ulong decompressedSize;
		public ulong decompressionMethod;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDecompressMemoryRegionEXT
	{
		public ulong srcAddress;
		public ulong dstAddress;
		public ulong compressedSize;
		public ulong decompressedSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDecompressMemoryInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong decompressionMethod;
		public uint regionCount;
		public VkDecompressMemoryRegionEXT* pRegions;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderCoreBuiltinsPropertiesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong shaderCoreMask;
		public uint shaderCoreCount;
		public uint shaderWarpsPerCore;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderCoreBuiltinsFeaturesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderCoreBuiltins;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkFrameBoundaryEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFrameBoundaryFlagsEXT flags;
		public ulong frameID;
		public uint imageCount;
		public VkImage* pImages;
		public uint bufferCount;
		public VkBuffer* pBuffers;
		public ulong tagName;
		public UIntPtr tagSize;
		public void* pTag;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceFrameBoundaryFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 frameBoundary;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDynamicRenderingUnusedAttachmentsFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 dynamicRenderingUnusedAttachments;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceInternallySynchronizedQueuesFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 internallySynchronizedQueues;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSurfacePresentModeKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPresentModeKHR presentMode;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSurfacePresentScalingCapabilitiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPresentScalingFlagsKHR supportedPresentScaling;
		public VkPresentGravityFlagsKHR supportedPresentGravityX;
		public VkPresentGravityFlagsKHR supportedPresentGravityY;
		public VkExtent2D minScaledImageExtent;
		public VkExtent2D maxScaledImageExtent;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSurfacePresentModeCompatibilityKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint presentModeCount;
		public VkPresentModeKHR* pPresentModes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceSwapchainMaintenance1FeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 swapchainMaintenance1;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSwapchainPresentFenceInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint swapchainCount;
		public VkFence* pFences;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSwapchainPresentModesCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint presentModeCount;
		public VkPresentModeKHR* pPresentModes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSwapchainPresentModeInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint swapchainCount;
		public VkPresentModeKHR* pPresentModes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSwapchainPresentScalingCreateInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPresentScalingFlagsKHR scalingBehavior;
		public VkPresentGravityFlagsKHR presentGravityX;
		public VkPresentGravityFlagsKHR presentGravityY;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkReleaseSwapchainImagesInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSwapchainKHR swapchain;
		public uint imageIndexCount;
		public uint* pImageIndices;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDepthBiasControlFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 depthBiasControl;
		public VkBool32 leastRepresentableValueForceUnormRepresentation;
		public VkBool32 floatRepresentation;
		public VkBool32 depthBiasExact;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceRayTracingInvocationReorderFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 rayTracingInvocationReorder;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceRayTracingInvocationReorderFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 rayTracingInvocationReorder;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceRayTracingInvocationReorderPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkRayTracingInvocationReorderModeEXT rayTracingInvocationReorderReorderingHint;
		public uint maxShaderBindingTableRecordIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceRayTracingInvocationReorderPropertiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkRayTracingInvocationReorderModeEXT rayTracingInvocationReorderReorderingHint;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceExtendedSparseAddressSpaceFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 extendedSparseAddressSpace;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceExtendedSparseAddressSpacePropertiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong extendedSparseAddressSpaceSize;
		public VkImageUsageFlags extendedSparseImageUsageFlags;
		public VkBufferUsageFlags extendedSparseBufferUsageFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDirectDriverLoadingInfoLUNARG
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public IntPtr pfnGetInstanceProcAddr;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDirectDriverLoadingListLUNARG
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDirectDriverLoadingModeLUNARG mode;
		public uint driverCount;
		public VkDirectDriverLoadingInfoLUNARG* pDrivers;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMultiviewPerViewViewportsFeaturesQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 multiviewPerViewViewports;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceRayTracingPositionFetchFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 rayTracingPositionFetch;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceImageSubresourceInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageCreateInfo* pCreateInfo;
		public VkImageSubresource2* pSubresource;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderCorePropertiesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint pixelRate;
		public uint texelRate;
		public uint fmaRate;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMultiviewPerViewRenderAreasFeaturesQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 multiviewPerViewRenderAreas;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMultiviewPerViewRenderAreasRenderPassBeginInfoQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint perViewRenderAreaCount;
		public VkRect2D* pPerViewRenderAreas;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkQueryLowLatencySupportNV
	{
		public VkStructureType sType;
		public void* pNext;
		public void* pQueriedLowLatencyData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryMapInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkMemoryMapFlags flags;
		public VkDeviceMemory memory;
		public ulong offset;
		public ulong size;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryUnmapInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkMemoryUnmapFlags flags;
		public VkDeviceMemory memory;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderObjectFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderObject;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderObjectPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public fixed byte shaderBinaryUUID[(int)VulkanNative.VK_UUID_SIZE];
		public uint shaderBinaryVersion;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkShaderCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkShaderCreateFlagsEXT flags;
		public VkShaderStageFlags stage;
		public VkShaderStageFlags nextStage;
		public VkShaderCodeTypeEXT codeType;
		public UIntPtr codeSize;
		public void* pCode;
		public byte* pName;
		public uint setLayoutCount;
		public VkDescriptorSetLayout* pSetLayouts;
		public uint pushConstantRangeCount;
		public VkPushConstantRange* pPushConstantRanges;
		public VkSpecializationInfo* pSpecializationInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderTileImageFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderTileImageColorReadAccess;
		public VkBool32 shaderTileImageDepthReadAccess;
		public VkBool32 shaderTileImageStencilReadAccess;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderTileImagePropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderTileImageCoherentReadAccelerated;
		public VkBool32 shaderTileImageReadSampleFromPixelRateInvocation;
		public VkBool32 shaderTileImageReadFromHelperInvocation;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImportScreenBufferInfoQNX
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr buffer;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkScreenBufferPropertiesQNX
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong allocationSize;
		public uint memoryTypeBits;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkScreenBufferFormatPropertiesQNX
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFormat format;
		public ulong externalFormat;
		public ulong screenUsage;
		public VkFormatFeatureFlags formatFeatures;
		public VkComponentMapping samplerYcbcrConversionComponents;
		public VkSamplerYcbcrModelConversion suggestedYcbcrModel;
		public VkSamplerYcbcrRange suggestedYcbcrRange;
		public VkChromaLocation suggestedXChromaOffset;
		public VkChromaLocation suggestedYChromaOffset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExternalFormatQNX
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong externalFormat;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceExternalMemoryScreenBufferFeaturesQNX
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 screenBufferImport;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCooperativeMatrixFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 cooperativeMatrix;
		public VkBool32 cooperativeMatrixRobustBufferAccess;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCooperativeMatrixPropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint MSize;
		public uint NSize;
		public uint KSize;
		public VkComponentTypeKHR AType;
		public VkComponentTypeKHR BType;
		public VkComponentTypeKHR CType;
		public VkComponentTypeKHR ResultType;
		public VkBool32 saturatingAccumulation;
		public VkScopeKHR scope;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCooperativeMatrixInfo2EXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkScopeKHR scope;
		public uint invocations;
		public uint subgroupSize;
		public VkCooperativeMatrixFlagsEXT flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCooperativeMatrixProperties2EXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint MGranularity;
		public uint NGranularity;
		public uint KGranularity;
		public VkComponentTypeKHR AType;
		public VkComponentTypeKHR BType;
		public VkComponentTypeKHR CType;
		public VkComponentTypeKHR ResultType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCooperativeMatrixPropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkShaderStageFlags cooperativeMatrixSupportedStages;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCooperativeMatrixConversionFeaturesQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 cooperativeMatrixConversion;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderEnqueuePropertiesAMDX
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxExecutionGraphDepth;
		public uint maxExecutionGraphShaderOutputNodes;
		public uint maxExecutionGraphShaderPayloadSize;
		public uint maxExecutionGraphShaderPayloadCount;
		public uint executionGraphDispatchAddressAlignment;
		public uint maxExecutionGraphWorkgroupCount_0;
		public uint maxExecutionGraphWorkgroupCount_1;
		public uint maxExecutionGraphWorkgroupCount_2;
		public uint maxExecutionGraphWorkgroups;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderEnqueueFeaturesAMDX
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderEnqueue;
		public VkBool32 shaderMeshEnqueue;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExecutionGraphPipelineCreateInfoAMDX
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipelineCreateFlags flags;
		public uint stageCount;
		public VkPipelineShaderStageCreateInfo* pStages;
		public VkPipelineLibraryCreateInfoKHR* pLibraryInfo;
		public VkPipelineLayout layout;
		public VkPipeline basePipelineHandle;
		public int basePipelineIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineShaderStageNodeCreateInfoAMDX
	{
		public VkStructureType sType;
		public void* pNext;
		public byte* pName;
		public uint index;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExecutionGraphPipelineScratchSizeAMDX
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong minSize;
		public ulong maxSize;
		public ulong sizeGranularity;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDispatchGraphInfoAMDX
	{
		public uint nodeIndex;
		public uint payloadCount;
		public VkDeviceOrHostAddressConstAMDX payloads;
		public ulong payloadStride;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDispatchGraphCountInfoAMDX
	{
		public uint count;
		public VkDeviceOrHostAddressConstAMDX infos;
		public ulong stride;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceAntiLagFeaturesAMD
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 antiLag;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAntiLagDataAMD
	{
		public VkStructureType sType;
		public void* pNext;
		public VkAntiLagModeAMD mode;
		public uint maxFPS;
		public VkAntiLagPresentationInfoAMD* pPresentationInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAntiLagPresentationInfoAMD
	{
		public VkStructureType sType;
		public void* pNext;
		public VkAntiLagStageAMD stage;
		public ulong frameIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBindMemoryStatus
	{
		public VkStructureType sType;
		public void* pNext;
		public VkResult* pResult;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceTileMemoryHeapFeaturesQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 tileMemoryHeap;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceTileMemoryHeapPropertiesQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 queueSubmitBoundary;
		public VkBool32 tileBufferTransfers;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkTileMemorySizeInfoQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong size;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkTileMemoryRequirementsQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong size;
		public ulong alignment;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBindDescriptorSetsInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkShaderStageFlags stageFlags;
		public VkPipelineLayout layout;
		public uint firstSet;
		public uint descriptorSetCount;
		public VkDescriptorSet* pDescriptorSets;
		public uint dynamicOffsetCount;
		public uint* pDynamicOffsets;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPushConstantsInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipelineLayout layout;
		public VkShaderStageFlags stageFlags;
		public uint offset;
		public uint size;
		public void* pValues;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPushDescriptorSetInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkShaderStageFlags stageFlags;
		public VkPipelineLayout layout;
		public uint set;
		public uint descriptorWriteCount;
		public VkWriteDescriptorSet* pDescriptorWrites;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPushDescriptorSetWithTemplateInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDescriptorUpdateTemplate descriptorUpdateTemplate;
		public VkPipelineLayout layout;
		public uint set;
		public void* pData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSetDescriptorBufferOffsetsInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkShaderStageFlags stageFlags;
		public VkPipelineLayout layout;
		public uint firstSet;
		public uint setCount;
		public uint* pBufferIndices;
		public ulong* pOffsets;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBindDescriptorBufferEmbeddedSamplersInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkShaderStageFlags stageFlags;
		public VkPipelineLayout layout;
		public uint set;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCubicClampFeaturesQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 cubicRangeClamp;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceYcbcrDegammaFeaturesQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 ycbcrDegamma;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSamplerYcbcrConversionYcbcrDegammaCreateInfoQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 enableYDegamma;
		public VkBool32 enableCbCrDegamma;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCubicWeightsFeaturesQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 selectableCubicWeights;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSamplerCubicWeightsCreateInfoQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkCubicFilterWeightsQCOM cubicWeights;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBlitImageCubicWeightsInfoQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkCubicFilterWeightsQCOM cubicWeights;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceImageProcessing2FeaturesQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 textureBlockMatch2;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceImageProcessing2PropertiesQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExtent2D maxBlockMatchWindow;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSamplerBlockMatchWindowCreateInfoQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExtent2D windowExtent;
		public VkBlockMatchWindowCompareModeQCOM windowCompareMode;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceImageProcessing3FeaturesQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 imageGatherLinear;
		public VkBool32 imageGatherExtendedModes;
		public VkBool32 blockMatchExtendedClampToEdge;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDescriptorPoolOverallocationFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 descriptorPoolOverallocation;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceLayeredDriverPropertiesMSFT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkLayeredDriverUnderlyingApiMSFT underlyingAPI;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePerStageDescriptorSetFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 perStageDescriptorSet;
		public VkBool32 dynamicPipelineLayout;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceExternalFormatResolveFeaturesANDROID
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 externalFormatResolve;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceExternalFormatResolvePropertiesANDROID
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 nullColorAttachmentWithExternalFormatResolve;
		public VkChromaLocation externalFormatResolveChromaOffsetX;
		public VkChromaLocation externalFormatResolveChromaOffsetY;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAndroidHardwareBufferFormatResolvePropertiesANDROID
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFormat colorAttachmentFormat;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkLatencySleepModeInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 lowLatencyMode;
		public VkBool32 lowLatencyBoost;
		public uint minimumIntervalUs;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkLatencySleepInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSemaphore signalSemaphore;
		public ulong value;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSetLatencyMarkerInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong presentID;
		public VkLatencyMarkerNV marker;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkGetLatencyMarkerInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint timingCount;
		public VkLatencyTimingsFrameReportNV* pTimings;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkLatencyTimingsFrameReportNV
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong presentID;
		public ulong inputSampleTimeUs;
		public ulong simStartTimeUs;
		public ulong simEndTimeUs;
		public ulong renderSubmitStartTimeUs;
		public ulong renderSubmitEndTimeUs;
		public ulong presentStartTimeUs;
		public ulong presentEndTimeUs;
		public ulong driverStartTimeUs;
		public ulong driverEndTimeUs;
		public ulong osRenderQueueStartTimeUs;
		public ulong osRenderQueueEndTimeUs;
		public ulong gpuRenderStartTimeUs;
		public ulong gpuRenderEndTimeUs;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkOutOfBandQueueTypeInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkOutOfBandQueueTypeNV queueType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkLatencySubmissionPresentIdNV
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong presentID;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSwapchainLatencyCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 latencyModeEnable;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkLatencySurfaceCapabilitiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint presentModeCount;
		public VkPresentModeKHR* pPresentModes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCudaKernelLaunchFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 cudaKernelLaunchFeatures;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCudaKernelLaunchPropertiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint computeCapabilityMinor;
		public uint computeCapabilityMajor;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceQueueShaderCoreControlCreateInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint shaderCoreCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceSchedulingControlsFeaturesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 schedulingControls;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceSchedulingControlsPropertiesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong schedulingControlsFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceSchedulingControlsDispatchParametersPropertiesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint schedulingControlsMaxWarpsCount;
		public uint schedulingControlsMaxQueuedBatchesCount;
		public uint schedulingControlsMaxWorkGroupBatchSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDispatchParametersARM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint workGroupBatchSize;
		public uint maxQueuedWorkGroupBatches;
		public uint maxWarpsPerShaderCore;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceRelaxedLineRasterizationFeaturesIMG
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 relaxedLineRasterization;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceRenderPassStripedFeaturesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 renderPassStriped;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceRenderPassStripedPropertiesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExtent2D renderPassStripeGranularity;
		public uint maxRenderPassStripes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderPassStripeInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkRect2D stripeArea;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderPassStripeBeginInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint stripeInfoCount;
		public VkRenderPassStripeInfoARM* pStripeInfos;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderPassStripeSubmitInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint stripeSemaphoreInfoCount;
		public VkSemaphoreSubmitInfo* pStripeSemaphoreInfos;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePipelineOpacityMicromapFeaturesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 pipelineOpacityMicromap;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderMaximalReconvergenceFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderMaximalReconvergence;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderSubgroupRotateFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderSubgroupRotate;
		public VkBool32 shaderSubgroupRotateClustered;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderExpectAssumeFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderExpectAssume;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderFloatControls2Features
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderFloatControls2;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDynamicRenderingLocalReadFeatures
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 dynamicRenderingLocalRead;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderingAttachmentLocationInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint colorAttachmentCount;
		public uint* pColorAttachmentLocations;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderingInputAttachmentIndexInfo
	{
		public VkStructureType sType;
		public void* pNext;
		public uint colorAttachmentCount;
		public uint* pColorAttachmentInputIndices;
		public uint* pDepthInputAttachmentIndex;
		public uint* pStencilInputAttachmentIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderQuadControlFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderQuadControl;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderAtomicFloat16VectorFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderFloat16VectorAtomics;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMapMemoryPlacedFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 memoryMapPlaced;
		public VkBool32 memoryMapRangePlaced;
		public VkBool32 memoryUnmapReserve;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMapMemoryPlacedPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong minPlacedMemoryMapAlignment;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryMapPlacedInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public void* pPlacedAddress;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderBfloat16FeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderBFloat16Type;
		public VkBool32 shaderBFloat16DotProduct;
		public VkBool32 shaderBFloat16CooperativeMatrix;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceRawAccessChainsFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderRawAccessChains;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCommandBufferInheritanceFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 commandBufferInheritance;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceImageAlignmentControlFeaturesMESA
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 imageAlignmentControl;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceImageAlignmentControlPropertiesMESA
	{
		public VkStructureType sType;
		public void* pNext;
		public uint supportedImageAlignmentMask;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageAlignmentControlCreateInfoMESA
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maximumRequestedAlignment;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderReplicatedCompositesFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderReplicatedComposites;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePresentModeFifoLatestReadyFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 presentModeFifoLatestReady;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDepthClampRangeEXT
	{
		public float minDepthClamp;
		public float maxDepthClamp;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCooperativeMatrix2FeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 cooperativeMatrixWorkgroupScope;
		public VkBool32 cooperativeMatrixFlexibleDimensions;
		public VkBool32 cooperativeMatrixReductions;
		public VkBool32 cooperativeMatrixConversions;
		public VkBool32 cooperativeMatrixPerElementOperations;
		public VkBool32 cooperativeMatrixTensorAddressing;
		public VkBool32 cooperativeMatrixBlockLoads;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCooperativeMatrix2PropertiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint cooperativeMatrixWorkgroupScopeMaxWorkgroupSize;
		public uint cooperativeMatrixFlexibleDimensionsMaxDimension;
		public uint cooperativeMatrixWorkgroupScopeReservedSharedMemory;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCooperativeMatrixFlexibleDimensionsPropertiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint MGranularity;
		public uint NGranularity;
		public uint KGranularity;
		public VkComponentTypeKHR AType;
		public VkComponentTypeKHR BType;
		public VkComponentTypeKHR CType;
		public VkComponentTypeKHR ResultType;
		public VkBool32 saturatingAccumulation;
		public VkScopeKHR scope;
		public uint workgroupInvocations;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCooperativeMatrixDecodeVectorFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 cooperativeMatrixDecodeVector;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceHdrVividFeaturesHUAWEI
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 hdrVivid;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceHdrSmpteSt209450FeaturesGOOGLE
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 hdrSmpteSt209450;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVertexAttributeRobustnessFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 vertexAttributeRobustness;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDenseGeometryFormatFeaturesAMDX
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 denseGeometryFormat;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAccelerationStructureDenseGeometryFormatTrianglesDataAMDX
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceOrHostAddressConstKHR compressedData;
		public ulong dataSize;
		public uint numTriangles;
		public uint numVertices;
		public uint maxPrimitiveIndex;
		public uint maxGeometryIndex;
		public VkCompressedTriangleFormatAMDX format;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDepthClampZeroOneFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 depthClampZeroOne;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCooperativeVectorFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 cooperativeVector;
		public VkBool32 cooperativeVectorTraining;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCooperativeVectorFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 cooperativeVector;
		public VkBool32 cooperativeVectorTraining;
		public VkBool32 cooperativeVectorRobustBufferAccess;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCooperativeVectorPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkComponentTypeKHR inputType;
		public VkComponentTypeKHR inputInterpretation;
		public VkComponentTypeKHR matrixInterpretation;
		public VkComponentTypeKHR biasInterpretation;
		public VkComponentTypeKHR resultType;
		public VkBool32 transpose;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCooperativeVectorPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkShaderStageFlags cooperativeVectorSupportedStages;
		public VkBool32 cooperativeVectorTrainingFloat16Accumulation;
		public VkBool32 cooperativeVectorTrainingFloat32Accumulation;
		public uint maxCooperativeVectorComponents;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkConvertCooperativeVectorMatrixInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public UIntPtr srcSize;
		public VkDeviceOrHostAddressConstKHR srcData;
		public UIntPtr* pDstSize;
		public VkDeviceOrHostAddressKHR dstData;
		public VkComponentTypeKHR srcComponentType;
		public VkComponentTypeKHR dstComponentType;
		public uint numRows;
		public uint numColumns;
		public VkCooperativeVectorMatrixLayoutEXT srcLayout;
		public UIntPtr srcStride;
		public VkCooperativeVectorMatrixLayoutEXT dstLayout;
		public UIntPtr dstStride;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceTileShadingFeaturesQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 tileShading;
		public VkBool32 tileShadingFragmentStage;
		public VkBool32 tileShadingColorAttachments;
		public VkBool32 tileShadingDepthAttachments;
		public VkBool32 tileShadingStencilAttachments;
		public VkBool32 tileShadingInputAttachments;
		public VkBool32 tileShadingSampledAttachments;
		public VkBool32 tileShadingPerTileDraw;
		public VkBool32 tileShadingPerTileDispatch;
		public VkBool32 tileShadingDispatchTile;
		public VkBool32 tileShadingApron;
		public VkBool32 tileShadingAnisotropicApron;
		public VkBool32 tileShadingAtomicOps;
		public VkBool32 tileShadingImageProcessing;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceTileShadingPropertiesQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxApronSize;
		public VkBool32 preferNonCoherent;
		public VkExtent2D tileGranularity;
		public VkExtent2D maxTileShadingRate;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderPassTileShadingCreateInfoQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkTileShadingRenderPassFlagsQCOM flags;
		public VkExtent2D tileApronSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPerTileBeginInfoQCOM
	{
		public VkStructureType sType;
		public void* pNext;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPerTileEndInfoQCOM
	{
		public VkStructureType sType;
		public void* pNext;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDispatchTileInfoQCOM
	{
		public VkStructureType sType;
		public void* pNext;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceFragmentDensityMapLayeredPropertiesVALVE
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxFragmentDensityMapLayers;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceFragmentDensityMapLayeredFeaturesVALVE
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 fragmentDensityMapLayered;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPipelineFragmentDensityMapLayeredCreateInfoVALVE
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxFragmentDensityMapLayers;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSetPresentConfigNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint numFramesPerBatch;
		public uint presentConfigFeedback;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePresentMeteringFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 presentMetering;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExternalComputeQueueDeviceCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint reservedExternalQueues;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExternalComputeQueueCreateInfoNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkQueue preferredQueue;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExternalComputeQueueDataParamsNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint deviceIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceExternalComputeQueuePropertiesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint externalDataSize;
		public uint maxExternalQueues;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderUniformBufferUnsizedArrayFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderUniformBufferUnsizedArray;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderMixedFloatDotProductFeaturesVALVE
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderMixedFloatDotProductFloat16AccFloat32;
		public VkBool32 shaderMixedFloatDotProductFloat16AccFloat16;
		public VkBool32 shaderMixedFloatDotProductBFloat16Acc;
		public VkBool32 shaderMixedFloatDotProductFloat8AccFloat32;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePrimitiveRestartIndexFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 primitiveRestartIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceFormatPackFeaturesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 formatPack;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceThrottleHintFeaturesSEC
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 throttleHint;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkThrottleHintSubmitInfoSEC
	{
		public VkStructureType sType;
		public void* pNext;
		public VkThrottleHintTypeSEC throttleHint;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkTensorDescriptionARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkTensorTilingARM tiling;
		public VkFormat format;
		public uint dimensionCount;
		public long* pDimensions;
		public long* pStrides;
		public ulong usage;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkTensorCreateInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong flags;
		public VkTensorDescriptionARM* pDescription;
		public VkSharingMode sharingMode;
		public uint queueFamilyIndexCount;
		public uint* pQueueFamilyIndices;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkTensorViewCreateInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong flags;
		public VkTensorARM tensor;
		public VkFormat format;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkTensorMemoryRequirementsInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkTensorARM tensor;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBindTensorMemoryInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkTensorARM tensor;
		public VkDeviceMemory memory;
		public ulong memoryOffset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkWriteDescriptorSetTensorARM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint tensorViewCount;
		public VkTensorViewARM* pTensorViews;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkTensorFormatPropertiesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong optimalTilingTensorFeatures;
		public ulong linearTilingTensorFeatures;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceTensorPropertiesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxTensorDimensionCount;
		public ulong maxTensorElements;
		public ulong maxPerDimensionTensorElements;
		public long maxTensorStride;
		public ulong maxTensorSize;
		public uint maxTensorShaderAccessArrayLength;
		public uint maxTensorShaderAccessSize;
		public uint maxDescriptorSetStorageTensors;
		public uint maxPerStageDescriptorSetStorageTensors;
		public uint maxDescriptorSetUpdateAfterBindStorageTensors;
		public uint maxPerStageDescriptorUpdateAfterBindStorageTensors;
		public VkBool32 shaderStorageTensorArrayNonUniformIndexingNative;
		public VkShaderStageFlags shaderTensorSupportedStages;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkTensorMemoryBarrierARM
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong srcStageMask;
		public ulong srcAccessMask;
		public ulong dstStageMask;
		public ulong dstAccessMask;
		public uint srcQueueFamilyIndex;
		public uint dstQueueFamilyIndex;
		public VkTensorARM tensor;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkTensorDependencyInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint tensorMemoryBarrierCount;
		public VkTensorMemoryBarrierARM* pTensorMemoryBarriers;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceTensorFeaturesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 tensorNonPacked;
		public VkBool32 shaderTensorAccess;
		public VkBool32 shaderStorageTensorArrayDynamicIndexing;
		public VkBool32 shaderStorageTensorArrayNonUniformIndexing;
		public VkBool32 descriptorBindingStorageTensorUpdateAfterBind;
		public VkBool32 tensors;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceTensorMemoryRequirementsARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkTensorCreateInfoARM* pCreateInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCopyTensorInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkTensorARM srcTensor;
		public VkTensorARM dstTensor;
		public uint regionCount;
		public VkTensorCopyARM* pRegions;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkTensorCopyARM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint dimensionCount;
		public ulong* pSrcOffset;
		public ulong* pDstOffset;
		public ulong* pExtent;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryDedicatedAllocateInfoTensorARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkTensorARM tensor;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDescriptorBufferTensorPropertiesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public UIntPtr tensorCaptureReplayDescriptorDataSize;
		public UIntPtr tensorViewCaptureReplayDescriptorDataSize;
		public UIntPtr tensorDescriptorSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDescriptorBufferTensorFeaturesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 descriptorBufferTensorDescriptors;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkTensorCaptureDescriptorDataInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkTensorARM tensor;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkTensorViewCaptureDescriptorDataInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkTensorViewARM tensorView;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorGetTensorInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkTensorViewARM tensorView;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkFrameBoundaryTensorsARM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint tensorCount;
		public VkTensorARM* pTensors;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceExternalTensorInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong flags;
		public VkTensorDescriptionARM* pDescription;
		public VkExternalMemoryHandleTypeFlags handleType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExternalTensorPropertiesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExternalMemoryProperties externalMemoryProperties;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExternalMemoryTensorCreateInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExternalMemoryHandleTypeFlags handleTypes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderFloat8FeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderFloat8;
		public VkBool32 shaderFloat8CooperativeMatrix;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSurfaceCreateInfoOHOS
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public IntPtr window;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDataGraphFeaturesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 dataGraph;
		public VkBool32 dataGraphUpdateAfterBind;
		public VkBool32 dataGraphSpecializationConstants;
		public VkBool32 dataGraphDescriptorBuffer;
		public VkBool32 dataGraphShaderModule;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDataGraphPipelineConstantTensorSemiStructuredSparsityInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint dimension;
		public uint zeroCount;
		public uint groupSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDataGraphPipelineConstantARM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint id;
		public void* pConstantData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDataGraphPipelineResourceInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint descriptorSet;
		public uint binding;
		public uint arrayElement;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDataGraphPipelineResourceInfoImageLayoutARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageLayout layout;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDataGraphPipelineCompilerControlCreateInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public byte* pVendorOptions;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDataGraphPipelineCreateInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong flags;
		public VkPipelineLayout layout;
		public uint resourceInfoCount;
		public VkDataGraphPipelineResourceInfoARM* pResourceInfos;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDataGraphPipelineShaderModuleCreateInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkShaderModule module;
		public byte* pName;
		public VkSpecializationInfo* pSpecializationInfo;
		public uint constantCount;
		public VkDataGraphPipelineConstantARM* pConstants;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDataGraphPipelineSessionCreateInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong flags;
		public VkPipeline dataGraphPipeline;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDataGraphPipelineSessionBindPointRequirementsInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDataGraphPipelineSessionARM session;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDataGraphPipelineSessionBindPointRequirementARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDataGraphPipelineSessionBindPointARM bindPoint;
		public VkDataGraphPipelineSessionBindPointTypeARM bindPointType;
		public uint numObjects;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDataGraphPipelineSessionMemoryRequirementsInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDataGraphPipelineSessionARM session;
		public VkDataGraphPipelineSessionBindPointARM bindPoint;
		public uint objectIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBindDataGraphPipelineSessionMemoryInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDataGraphPipelineSessionARM session;
		public VkDataGraphPipelineSessionBindPointARM bindPoint;
		public uint objectIndex;
		public VkDeviceMemory memory;
		public ulong memoryOffset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDataGraphPipelineInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPipeline dataGraphPipeline;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDataGraphPipelinePropertyQueryResultARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDataGraphPipelinePropertyARM property;
		public VkBool32 isText;
		public UIntPtr dataSize;
		public void* pData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDataGraphPipelineIdentifierCreateInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint identifierSize;
		public byte* pIdentifier;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDataGraphPipelineDispatchInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDataGraphProcessingEngineARM
	{
		public VkPhysicalDeviceDataGraphProcessingEngineTypeARM type;
		public VkBool32 isForeign;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDataGraphOperationSupportARM
	{
		public VkPhysicalDeviceDataGraphOperationTypeARM operationType;
		public fixed byte name[(int)VulkanNative.VK_MAX_PHYSICAL_DEVICE_DATA_GRAPH_OPERATION_SET_NAME_SIZE_ARM];
		public uint version;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkQueueFamilyDataGraphPropertiesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPhysicalDeviceDataGraphProcessingEngineARM engine;
		public VkPhysicalDeviceDataGraphOperationSupportARM operation;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceQueueFamilyDataGraphProcessingEngineInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint queueFamilyIndex;
		public VkPhysicalDeviceDataGraphProcessingEngineTypeARM engineType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkQueueFamilyDataGraphProcessingEnginePropertiesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkExternalSemaphoreHandleTypeFlags foreignSemaphoreHandleTypes;
		public VkExternalMemoryHandleTypeFlags foreignMemoryHandleTypes;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDataGraphProcessingEngineCreateInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint processingEngineCount;
		public VkPhysicalDeviceDataGraphProcessingEngineARM* pProcessingEngines;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePipelineCacheIncrementalModeFeaturesSEC
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 pipelineCacheIncrementalMode;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDataGraphPipelineBuiltinModelCreateInfoQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPhysicalDeviceDataGraphOperationSupportARM* pOperation;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDataGraphModelFeaturesQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 dataGraphModel;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderUntypedPointersFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderUntypedPointers;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkNativeBufferOHOS
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr handle;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSwapchainImageCreateInfoOHOS
	{
		public VkStructureType sType;
		public void* pNext;
		public VkSwapchainImageUsageFlagsOHOS usage;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePresentationPropertiesOHOS
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 sharedImage;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVideoEncodeRgbConversionFeaturesVALVE
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 videoEncodeRgbConversion;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeRgbConversionCapabilitiesVALVE
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoEncodeRgbModelConversionFlagsVALVE rgbModels;
		public VkVideoEncodeRgbRangeCompressionFlagsVALVE rgbRanges;
		public VkVideoEncodeRgbChromaOffsetFlagsVALVE xChromaOffsets;
		public VkVideoEncodeRgbChromaOffsetFlagsVALVE yChromaOffsets;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeProfileRgbConversionInfoVALVE
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 performEncodeRgbConversion;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkVideoEncodeSessionRgbConversionCreateInfoVALVE
	{
		public VkStructureType sType;
		public void* pNext;
		public VkVideoEncodeRgbModelConversionFlagsVALVE rgbModel;
		public VkVideoEncodeRgbRangeCompressionFlagsVALVE rgbRange;
		public VkVideoEncodeRgbChromaOffsetFlagsVALVE xChromaOffset;
		public VkVideoEncodeRgbChromaOffsetFlagsVALVE yChromaOffset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShader64BitIndexingFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shader64BitIndexing;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkNativeBufferUsageOHOS
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong OHOSNativeBufferUsage;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkNativeBufferPropertiesOHOS
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong allocationSize;
		public uint memoryTypeBits;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkNativeBufferFormatPropertiesOHOS
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFormat format;
		public ulong externalFormat;
		public VkFormatFeatureFlags formatFeatures;
		public VkComponentMapping samplerYcbcrConversionComponents;
		public VkSamplerYcbcrModelConversion suggestedYcbcrModel;
		public VkSamplerYcbcrRange suggestedYcbcrRange;
		public VkChromaLocation suggestedXChromaOffset;
		public VkChromaLocation suggestedYChromaOffset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImportNativeBufferInfoOHOS
	{
		public VkStructureType sType;
		public void* pNext;
		public IntPtr buffer;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryGetNativeBufferInfoOHOS
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceMemory memory;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkExternalFormatOHOS
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong externalFormat;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPerfHintInfoQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkPerfHintTypeQCOM type;
		public uint scale;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceQueuePerfHintFeaturesQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 queuePerfHint;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceQueuePerfHintPropertiesQCOM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkQueueFlags supportedQueues;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePerformanceCountersByRegionFeaturesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 performanceCountersByRegion;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDevicePerformanceCountersByRegionPropertiesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxPerRegionPerformanceCounters;
		public VkExtent2D performanceCounterRegionSize;
		public uint rowStrideAlignment;
		public uint regionAlignment;
		public VkBool32 identityTransformOrder;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPerformanceCounterARM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint counterID;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPerformanceCounterDescriptionARM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint flags;
		public fixed byte name[(int)VulkanNative.VK_MAX_DESCRIPTION_SIZE];
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkRenderPassPerformanceCountersByRegionBeginInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint counterAddressCount;
		public ulong* pCounterAddresses;
		public VkBool32 serializeRegions;
		public uint counterIndexCount;
		public uint* pCounterIndices;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkComputeOccupancyPriorityParametersNV
	{
		public VkStructureType sType;
		public void* pNext;
		public float occupancyPriority;
		public float occupancyThrottling;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceComputeOccupancyPriorityFeaturesNV
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 computeOccupancyPriority;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderLongVectorFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 longVector;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderLongVectorPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxVectorComponents;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceTextureCompressionASTC3DFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 textureCompressionASTC_3D;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderSubgroupPartitionedFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderSubgroupPartitioned;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkHostAddressRangeEXT
	{
		public void* address;
		public UIntPtr size;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkHostAddressRangeConstEXT
	{
		public void* address;
		public UIntPtr size;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkTexelBufferDescriptorInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFormat format;
		public VkDeviceAddressRangeKHR addressRange;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageDescriptorInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageViewCreateInfo* pView;
		public VkImageLayout layout;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkResourceDescriptorInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDescriptorType type;
		public VkResourceDescriptorDataEXT data;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBindHeapInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceAddressRangeKHR heapRange;
		public ulong reservedRangeOffset;
		public ulong reservedRangeSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPushDataInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint offset;
		public VkHostAddressRangeConstEXT data;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorMappingSourceConstantOffsetEXT
	{
		public uint heapOffset;
		public uint heapArrayStride;
		public VkSamplerCreateInfo* pEmbeddedSampler;
		public uint samplerHeapOffset;
		public uint samplerHeapArrayStride;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorMappingSourcePushIndexEXT
	{
		public uint heapOffset;
		public uint pushOffset;
		public uint heapIndexStride;
		public uint heapArrayStride;
		public VkSamplerCreateInfo* pEmbeddedSampler;
		public VkBool32 useCombinedImageSamplerIndex;
		public uint samplerHeapOffset;
		public uint samplerPushOffset;
		public uint samplerHeapIndexStride;
		public uint samplerHeapArrayStride;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorMappingSourceIndirectIndexEXT
	{
		public uint heapOffset;
		public uint pushOffset;
		public uint addressOffset;
		public uint heapIndexStride;
		public uint heapArrayStride;
		public VkSamplerCreateInfo* pEmbeddedSampler;
		public VkBool32 useCombinedImageSamplerIndex;
		public uint samplerHeapOffset;
		public uint samplerPushOffset;
		public uint samplerAddressOffset;
		public uint samplerHeapIndexStride;
		public uint samplerHeapArrayStride;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorMappingSourceIndirectIndexArrayEXT
	{
		public uint heapOffset;
		public uint pushOffset;
		public uint addressOffset;
		public uint heapIndexStride;
		public VkSamplerCreateInfo* pEmbeddedSampler;
		public VkBool32 useCombinedImageSamplerIndex;
		public uint samplerHeapOffset;
		public uint samplerPushOffset;
		public uint samplerAddressOffset;
		public uint samplerHeapIndexStride;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorMappingSourceHeapDataEXT
	{
		public uint heapOffset;
		public uint pushOffset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorMappingSourceShaderRecordIndexEXT
	{
		public uint heapOffset;
		public uint shaderRecordOffset;
		public uint heapIndexStride;
		public uint heapArrayStride;
		public VkSamplerCreateInfo* pEmbeddedSampler;
		public VkBool32 useCombinedImageSamplerIndex;
		public uint samplerHeapOffset;
		public uint samplerShaderRecordOffset;
		public uint samplerHeapIndexStride;
		public uint samplerHeapArrayStride;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorMappingSourceIndirectAddressEXT
	{
		public uint pushOffset;
		public uint addressOffset;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDescriptorSetAndBindingMappingEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint descriptorSet;
		public uint firstBinding;
		public uint bindingCount;
		public VkSpirvResourceTypeFlagsEXT resourceMask;
		public VkDescriptorMappingSourceEXT source;
		public VkDescriptorMappingSourceDataEXT sourceData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkShaderDescriptorSetAndBindingMappingInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint mappingCount;
		public VkDescriptorSetAndBindingMappingEXT* pMappings;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSamplerCustomBorderColorIndexCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint index;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkOpaqueCaptureDataCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkHostAddressRangeConstEXT* pData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkIndirectCommandsLayoutPushDataTokenNV
	{
		public VkStructureType sType;
		public void* pNext;
		public uint pushDataOffset;
		public uint pushDataSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkSubsampledImageFormatPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint subsampledImageDescriptorCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderSplitBarrierFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderSplitBarrier;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderSplitBarrierPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public uint splitBarrierReservedSharedMemory;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDescriptorHeapFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 descriptorHeap;
		public VkBool32 descriptorHeapCaptureReplay;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDescriptorHeapPropertiesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong samplerHeapAlignment;
		public ulong resourceHeapAlignment;
		public ulong maxSamplerHeapSize;
		public ulong maxResourceHeapSize;
		public ulong minSamplerHeapReservedRange;
		public ulong minSamplerHeapReservedRangeWithEmbedded;
		public ulong minResourceHeapReservedRange;
		public ulong samplerDescriptorSize;
		public ulong imageDescriptorSize;
		public ulong bufferDescriptorSize;
		public ulong samplerDescriptorAlignment;
		public ulong imageDescriptorAlignment;
		public ulong bufferDescriptorAlignment;
		public ulong maxPushDataSize;
		public UIntPtr imageCaptureReplayOpaqueDataSize;
		public uint maxDescriptorHeapEmbeddedSamplers;
		public uint samplerYcbcrConversionCount;
		public VkBool32 sparseDescriptorHeaps;
		public VkBool32 protectedDescriptorHeaps;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCommandBufferInheritanceDescriptorHeapInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBindHeapInfoEXT* pSamplerHeapBindInfo;
		public VkBindHeapInfoEXT* pResourceHeapBindInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDescriptorHeapTensorPropertiesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong tensorDescriptorSize;
		public ulong tensorDescriptorAlignment;
		public UIntPtr tensorCaptureReplayOpaqueDataSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderInstrumentationFeaturesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderInstrumentation;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderInstrumentationPropertiesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint numMetrics;
		public VkBool32 perBasicBlockGranularity;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkShaderInstrumentationCreateInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkShaderInstrumentationMetricDescriptionARM
	{
		public VkStructureType sType;
		public void* pNext;
		public fixed byte name[(int)VulkanNative.VK_MAX_DESCRIPTION_SIZE];
		public fixed byte description[(int)VulkanNative.VK_MAX_DESCRIPTION_SIZE];
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkShaderInstrumentationMetricDataHeaderARM
	{
		public uint resultIndex;
		public uint resultSubIndex;
		public VkShaderStageFlags stages;
		public uint basicBlockIndex;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceAddressRangeKHR
	{
		public ulong address;
		public ulong size;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceMemoryCopyKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceAddressRangeKHR srcRange;
		public VkAddressCommandFlagsKHR srcFlags;
		public VkDeviceAddressRangeKHR dstRange;
		public VkAddressCommandFlagsKHR dstFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCopyDeviceMemoryInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint regionCount;
		public VkDeviceMemoryCopyKHR* pRegions;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceMemoryImageCopyKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceAddressRangeKHR addressRange;
		public VkAddressCommandFlagsKHR addressFlags;
		public uint addressRowLength;
		public uint addressImageHeight;
		public VkImageSubresourceLayers imageSubresource;
		public VkImageLayout imageLayout;
		public VkOffset3D imageOffset;
		public VkExtent3D imageExtent;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkCopyDeviceMemoryImageInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImage image;
		public uint regionCount;
		public VkDeviceMemoryImageCopyKHR* pRegions;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryRangeBarriersInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public uint memoryRangeBarrierCount;
		public VkMemoryRangeBarrierKHR* pMemoryRangeBarriers;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryRangeBarrierKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong srcStageMask;
		public ulong srcAccessMask;
		public ulong dstStageMask;
		public ulong dstAccessMask;
		public uint srcQueueFamilyIndex;
		public uint dstQueueFamilyIndex;
		public VkDeviceAddressRangeKHR addressRange;
		public VkAddressCommandFlagsKHR addressFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDeviceAddressCommandsFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 deviceAddressCommands;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceVertexAddressBindingUnrestrictedFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 vertexAddressBindingUnrestricted;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkConditionalRenderingBeginInfo2EXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceAddressRangeKHR addressRange;
		public VkAddressCommandFlagsKHR addressFlags;
		public VkConditionalRenderingFlagsEXT flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkAccelerationStructureCreateInfo2KHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkAccelerationStructureCreateFlagsKHR createFlags;
		public VkDeviceAddressRangeKHR addressRange;
		public VkAddressCommandFlagsKHR addressFlags;
		public VkAccelerationStructureTypeKHR type;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBindIndexBuffer3InfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceAddressRangeKHR addressRange;
		public VkAddressCommandFlagsKHR addressFlags;
		public VkIndexType indexType;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBindVertexBuffer3InfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 setStride;
		public VkStridedDeviceAddressRangeKHR addressRange;
		public VkAddressCommandFlagsKHR addressFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDrawIndirect2InfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkStridedDeviceAddressRangeKHR addressRange;
		public VkAddressCommandFlagsKHR addressFlags;
		public uint drawCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDrawIndirectCount2InfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkStridedDeviceAddressRangeKHR addressRange;
		public VkAddressCommandFlagsKHR addressFlags;
		public VkDeviceAddressRangeKHR countAddressRange;
		public VkAddressCommandFlagsKHR countAddressFlags;
		public uint maxDrawCount;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDispatchIndirect2InfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceAddressRangeKHR addressRange;
		public VkAddressCommandFlagsKHR addressFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBindTransformFeedbackBuffer2InfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDeviceAddressRangeKHR addressRange;
		public VkAddressCommandFlagsKHR addressFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkMemoryMarkerInfoAMD
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong stage;
		public VkDeviceAddressRangeKHR dstRange;
		public VkAddressCommandFlagsKHR dstFlags;
		public uint marker;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderConstantDataFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderConstantData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderAbortFeaturesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderAbort;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderAbortPropertiesKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong maxShaderAbortMessageSize;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDeviceFaultShaderAbortMessageInfoKHR
	{
		public VkStructureType sType;
		public void* pNext;
		public ulong messageDataSize;
		public void* pMessageData;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDataGraphTOSANameQualityARM
	{
		public fixed byte name[(int)VulkanNative.VK_MAX_DATA_GRAPH_TOSA_NAME_SIZE_ARM];
		public VkDataGraphTOSAQualityFlagsARM qualityFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkQueueFamilyDataGraphTOSAPropertiesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint profileCount;
		public VkDataGraphTOSANameQualityARM* pProfiles;
		public uint extensionCount;
		public VkDataGraphTOSANameQualityARM* pExtensions;
		public VkDataGraphTOSALevelARM level;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDataGraphPipelineSingleNodeConnectionARM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint set;
		public uint binding;
		public VkDataGraphPipelineNodeConnectionTypeARM connection;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceDataGraphOpticalFlowFeaturesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 dataGraphOpticalFlow;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkQueueFamilyDataGraphOpticalFlowPropertiesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDataGraphOpticalFlowGridSizeFlagsARM supportedOutputGridSizes;
		public VkDataGraphOpticalFlowGridSizeFlagsARM supportedHintGridSizes;
		public VkBool32 hintSupported;
		public VkBool32 costSupported;
		public uint minWidth;
		public uint minHeight;
		public uint maxWidth;
		public uint maxHeight;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDataGraphOpticalFlowImageFormatInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDataGraphOpticalFlowImageUsageFlagsARM usage;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDataGraphOpticalFlowImageFormatPropertiesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkFormat format;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDataGraphPipelineSingleNodeCreateInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDataGraphPipelineNodeTypeARM nodeType;
		public uint connectionCount;
		public VkDataGraphPipelineSingleNodeConnectionARM* pConnections;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDataGraphPipelineOpticalFlowCreateInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public uint width;
		public uint height;
		public VkFormat imageFormat;
		public VkFormat flowVectorFormat;
		public VkFormat costFormat;
		public VkDataGraphOpticalFlowGridSizeFlagsARM outputGridSize;
		public VkDataGraphOpticalFlowGridSizeFlagsARM hintGridSize;
		public VkDataGraphOpticalFlowPerformanceLevelARM performanceLevel;
		public VkDataGraphOpticalFlowCreateFlagsARM flags;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkDataGraphPipelineOpticalFlowDispatchInfoARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkDataGraphOpticalFlowExecuteFlagsARM flags;
		public uint meanFlowL1NormHint;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceMultiLevelAccelerationStructureFeaturesAMDX
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 multiLevelAccelerationStructure;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceImageTilingControlFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 imageTilingControl;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkImageTilingControlCreateInfoEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkImageTilingControlEXT tilingControl;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceShaderOCPMicroscalingTypesFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 shaderFloat4;
		public VkBool32 shaderFloat6;
		public VkBool32 shaderFloat8UnsignedE8M0;
		public VkBool32 shaderMXInt8;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCooperativeMatrixMaintenance1FeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 cooperativeMatrixProperties2;
		public VkBool32 cooperativeMatrixReductions;
		public VkBool32 cooperativeMatrixConversions;
		public VkBool32 cooperativeMatrixPerElementOperations;
		public VkBool32 cooperativeMatrixGetCoordinate;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceBufferDeviceAddressAllocationAlignmentFeaturesVALVE
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 bufferDeviceAddressAllocationAlignment;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceBufferDeviceAddressAllocationAlignmentPropertiesVALVE
	{
		public VkStructureType sType;
		public void* pNext;
		public uint maxBufferDeviceAddressAllocationAlignment;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkBufferDeviceAddressAlignmentAllocateInfoVALVE
	{
		public VkStructureType sType;
		public void* pNext;
		public uint alignment;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceInfoPropertiesINTEL
	{
		public VkStructureType sType;
		public void* pNext;
		public uint deviceIpVersionArch;
		public uint deviceIpVersionRelease;
		public uint deviceIpVersionRevision;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceCooperativeMatrixLayoutsFeaturesARM
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 cooperativeMatrixArmLayouts;
	}

	[StructLayout(LayoutKind.Sequential)]
	public unsafe partial struct VkPhysicalDeviceExternalSemaphoreDrmSyncobjFeaturesEXT
	{
		public VkStructureType sType;
		public void* pNext;
		public VkBool32 externalSemaphoreDrmSyncobj;
	}

}

