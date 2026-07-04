package com.walletapp.di

import android.content.Context
import androidx.room.Room
import com.walletapp.data.db.LoyaltyCardDao
import com.walletapp.data.db.WalletDatabase
import com.walletapp.data.repository.CardRepository
import dagger.Module
import dagger.Provides
import dagger.hilt.InstallIn
import dagger.hilt.android.qualifiers.ApplicationContext
import dagger.hilt.components.SingletonComponent
import javax.inject.Singleton

@Module
@InstallIn(SingletonComponent::class)
object AppModule {

    @Singleton
    @Provides
    fun provideWalletDatabase(
        @ApplicationContext context: Context
    ): WalletDatabase =
        Room.databaseBuilder(
            context,
            WalletDatabase::class.java,
            "wallet_database"
        ).build()

    @Singleton
    @Provides
    fun provideCardDao(database: WalletDatabase): LoyaltyCardDao =
        database.loyaltyCardDao()

    @Singleton
    @Provides
    fun provideCardRepository(cardDao: LoyaltyCardDao): CardRepository =
        CardRepository(cardDao)
}
